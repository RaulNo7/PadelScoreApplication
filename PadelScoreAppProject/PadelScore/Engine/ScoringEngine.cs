using PadelScore.Models;

namespace PadelScore.Engine;

public static class ScoringEngine
{
    private static readonly int[] PointValues = [0, 15, 30, 40];

    public static MatchState CreateMatch(
        PlayerInfo teamAPlayer1, PlayerInfo teamAPlayer2,
        PlayerInfo teamBPlayer1, PlayerInfo teamBPlayer2,
        MatchSettings settings, Team firstServingTeam, PlayerInfo firstServer)
    {
        var teamA = new TeamInfo(teamAPlayer1, teamAPlayer2);
        var teamB = new TeamInfo(teamBPlayer1, teamBPlayer2);

        var state = new MatchState
        {
            TeamA = teamA,
            TeamB = teamB,
            Settings = settings,
            Status = MatchStatus.InProgress,
            CurrentSetIndex = 0,
            CurrentGame = new GameState(),
            Sets = [new SetState()],
            OriginalServingTeam = firstServingTeam,
            OriginalServingPlayer = firstServer,
            ServeState = ServeRotationService.InitializeServe(
                firstServingTeam, firstServer, teamA, teamB)
        };

        return state;
    }

    public static MatchState ScorePoint(MatchState state, Team scoringTeam)
    {
        if (state.Status != MatchStatus.InProgress)
            return state;

        var next = state.Clone();

        // 1. Push point event to history
        next.PointHistory.Add(new PointEvent { ScoringTeam = scoringTeam });

        // 2. Is it a tiebreak?
        if (next.CurrentGame.IsTiebreak)
        {
            return HandleTiebreakPoint(next, scoringTeam);
        }

        // 3. Apply point to current game
        return HandleRegularPoint(next, scoringTeam);
    }

    public static MatchState UndoLastPoint(MatchState state)
    {
        if (state.PointHistory.Count == 0)
            return state;

        var history = state.PointHistory.Take(state.PointHistory.Count - 1).ToList();

        var fresh = CreateMatch(
            state.TeamA.Player1, state.TeamA.Player2,
            state.TeamB.Player1, state.TeamB.Player2,
            new MatchSettings
            {
                DeuceMode = state.Settings.DeuceMode,
                SetsToWin = state.Settings.SetsToWin,
                MatchFormat = state.Settings.MatchFormat
            },
            state.OriginalServingTeam,
            state.OriginalServingPlayer);

        fresh.Id = state.Id;
        fresh.CreatedAt = state.CreatedAt;

        foreach (var point in history)
        {
            fresh = ScorePoint(fresh, point.ScoringTeam);
        }

        return fresh;
    }

    public static string FormatGameScore(GameState game)
    {
        if (game.IsTiebreak)
            return $"{game.TiebreakPointsA}-{game.TiebreakPointsB}";

        if (game.IsDeuce)
        {
            if (game.Advantage == null)
                return $"Deuce {game.DeuceCount}";
            return $"Ad {(game.Advantage == Team.A ? "A" : "B")} {game.DeuceCount}";
        }

        string scoreA = game.PointsA < 4 ? PointValues[game.PointsA].ToString() : "G";
        string scoreB = game.PointsB < 4 ? PointValues[game.PointsB].ToString() : "G";
        return $"{scoreA}-{scoreB}";
    }

    public static string FormatMatchSummary(MatchState state)
    {
        var setScores = state.Sets
            .Where(s => s.Winner != null || s.GamesA > 0 || s.GamesB > 0)
            .Select(s =>
            {
                var score = $"{s.GamesA}-{s.GamesB}";
                if (s.TiebreakPointsA.HasValue)
                    score += $"({s.TiebreakPointsA}-{s.TiebreakPointsB})";
                return score;
            });
        return string.Join(", ", setScores);
    }

    public static string GetServerDisplay(ServeState serve)
    {
        string teamLabel = serve.ServingTeam == Team.A ? "Team A" : "Team B";
        return $"Serving: {serve.ServingPlayer.Name} ({teamLabel})";
    }

    #region Private helpers

    private static MatchState HandleTiebreakPoint(MatchState state, Team scoringTeam)
    {
        int targetPoints = MatchRules.IsMaxiTiebreak(state) ? 10 : 7;
        var (gameWon, winner, updatedGame) = TiebreakRules.ScoreTiebreakPoint(
            state.CurrentGame, scoringTeam, targetPoints);

        state.CurrentGame = updatedGame;

        if (gameWon && winner != null)
        {
            return HandleGameWon(state, winner.Value);
        }

        // Rotate serve in tiebreak
        int totalTBPoints = state.CurrentGame.TiebreakPointsA + state.CurrentGame.TiebreakPointsB;
        state.ServeState = ServeRotationService.RotateTiebreakServe(
            state.ServeState, totalTBPoints, state.TeamA, state.TeamB);

        return state;
    }

    private static MatchState HandleRegularPoint(MatchState state, Team scoringTeam)
    {
        var game = state.CurrentGame;

        // Check if at deuce
        if (game.IsDeuce)
        {
            var deuceResult = DeuceResolver.ResolveDeucePoint(
                game, scoringTeam, state.Settings.DeuceMode);

            state.CurrentGame = deuceResult.UpdatedGame;

            if (deuceResult.Result == GameResult.GameWon && deuceResult.Winner != null)
            {
                return HandleGameWon(state, deuceResult.Winner.Value);
            }

            return state;
        }

        // Regular point increment
        if (scoringTeam == Team.A)
            game.PointsA++;
        else
            game.PointsB++;

        // Check for deuce entry (both at 3 = both at 40)
        if (game.PointsA == 3 && game.PointsB == 3)
        {
            game.IsDeuce = true;
            game.DeuceCount = 1;

            // In golden point mode, deuce is immediately decisive
            if (state.Settings.DeuceMode == DeuceMode.GoldenPoint)
            {
                // Don't resolve yet — deuce was just entered, no one scored the deuce point yet
                // The next ScorePoint call will resolve via DeuceResolver
            }

            return state;
        }

        // Check if game is won (scored past 40 without deuce)
        var (won, winner) = MatchRules.IsGameWon(game, state.Settings.DeuceMode);
        if (won && winner != null)
        {
            return HandleGameWon(state, winner.Value);
        }

        return state;
    }

    private static MatchState HandleGameWon(MatchState state, Team winner)
    {
        var set = state.Sets[state.CurrentSetIndex];
        bool isMaxi = MatchRules.IsMaxiTiebreak(state);

        // Save tiebreak scores to the set for later display
        if (state.CurrentGame.IsTiebreak)
        {
            set.TiebreakPointsA = state.CurrentGame.TiebreakPointsA;
            set.TiebreakPointsB = state.CurrentGame.TiebreakPointsB;
        }

        if (isMaxi)
        {
            // Maxi tiebreak: display as 7-6
            set.GamesA = winner == Team.A ? 7 : 6;
            set.GamesB = winner == Team.B ? 7 : 6;
        }
        else
        {
            if (winner == Team.A)
                set.GamesA++;
            else
                set.GamesB++;
        }

        // Check if set is won
        var (setWon, setWinner) = MatchRules.IsSetWon(set);
        if (setWon && setWinner != null)
        {
            set.Winner = setWinner;
            return HandleSetWon(state, setWinner.Value);
        }

        // Check for tiebreak
        if (MatchRules.IsTiebreakNeeded(set))
        {
            state.CurrentGame = new GameState { IsTiebreak = true };
        }
        else
        {
            state.CurrentGame = new GameState();
        }

        // Rotate serve
        state.ServeState = ServeRotationService.RotateServe(
            state.ServeState, state.TeamA, state.TeamB,
            isNewSet: false, isTiebreak: state.CurrentGame.IsTiebreak);

        return state;
    }

    private static MatchState HandleSetWon(MatchState state, Team winner)
    {
        // Check if match is won
        var (matchWon, matchWinner) = MatchRules.IsMatchWon(state);
        if (matchWon && matchWinner != null)
        {
            state.Status = MatchStatus.Completed;
            state.Winner = matchWinner;
            state.CompletedAt = DateTime.UtcNow;
            return state;
        }

        // Start new set
        state.CurrentSetIndex++;
        state.Sets.Add(new SetState());

        // In Maxi mode, set 3 (index 2) is a super tiebreak
        bool isMaxiSet = MatchRules.IsMaxiTiebreak(state);
        state.CurrentGame = isMaxiSet
            ? new GameState { IsTiebreak = true }
            : new GameState();

        // Rotate serve for new set
        state.ServeState = ServeRotationService.RotateServe(
            state.ServeState, state.TeamA, state.TeamB,
            isNewSet: true, isTiebreak: isMaxiSet);

        return state;
    }

    #endregion
}
