#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PadelScore.Engine;
using PadelScore.Models;
using PadelScore.Services;

namespace PadelScore.ViewModels;

public partial class ScoreboardViewModel : ObservableObject
{
    private readonly MatchRepository _repository;
    private readonly PreferencesService _preferences;
    private readonly ActiveMatchService _activeMatch;

    [ObservableProperty]
    private MatchState _matchState = new();

    [ObservableProperty]
    private string _gameScore = "0-0";

    [ObservableProperty]
    private string _serverDisplay = string.Empty;

    [ObservableProperty]
    private string _deuceModeLabel = string.Empty;

    [ObservableProperty]
    private bool _isMatchPoint;

    [ObservableProperty]
    private bool _isSetPoint;

    [ObservableProperty]
    private bool _isKillerPoint;

    [ObservableProperty]
    private bool _isStarPoint;

    [ObservableProperty]
    private bool _isTiebreak;

    [ObservableProperty]
    private string _tiebreakScore = string.Empty;

    [ObservableProperty]
    private bool _isMatchCompleted;

    [ObservableProperty]
    private string _winnerDisplay = string.Empty;

    public ScoreboardViewModel(MatchRepository repository, PreferencesService preferences, ActiveMatchService activeMatch)
    {
        _repository = repository;
        _preferences = preferences;
        _activeMatch = activeMatch;
    }

    public void LoadMatch()
    {
        if (_activeMatch.CurrentMatch != null)
        {
            MatchState = _activeMatch.CurrentMatch;
            UpdateDisplayProperties();
        }
    }

    [RelayCommand]
    private async Task ScoreTeamA()
    {
        await ScorePoint(Team.A);
    }

    [RelayCommand]
    private async Task ScoreTeamB()
    {
        await ScorePoint(Team.B);
    }

    [RelayCommand]
    private async Task Undo()
    {
        try
        {
            if (MatchState.PointHistory.Count == 0) return;

            MatchState = ScoringEngine.UndoLastPoint(MatchState);
            UpdateDisplayProperties();
            await _repository.SaveMatchAsync(MatchState);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    [RelayCommand]
    private void OverrideServer(PlayerInfo player)
    {
        var team = player.Id == MatchState.TeamA.Player1.Id || player.Id == MatchState.TeamA.Player2.Id
            ? Team.A : Team.B;

        var next = MatchState.Clone();
        next.ServeState = ServeRotationService.OverrideServer(next.ServeState, team, player);
        MatchState = next;
        UpdateDisplayProperties();
    }

    [RelayCommand]
    private async Task EndMatch()
    {
        try
        {
            var next = MatchState.Clone();
            next.Status = MatchStatus.Completed;
            next.CompletedAt = DateTime.UtcNow;
            MatchState = next;
            UpdateDisplayProperties();
            await _repository.SaveMatchAsync(MatchState);
            await Shell.Current.GoToAsync("//main/history");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    private async Task ScorePoint(Team team)
    {
        try
        {
            if (MatchState.Status != MatchStatus.InProgress) return;

            try
            {
                if (_preferences.HapticFeedbackEnabled)
                    HapticFeedback.Default.Perform(HapticFeedbackType.Click);
            }
            catch
            {
                // Haptic feedback is non-essential; ignore failures
            }

            MatchState = ScoringEngine.ScorePoint(MatchState, team);
            _activeMatch.CurrentMatch = MatchState;
            UpdateDisplayProperties();
            await _repository.SaveMatchAsync(MatchState);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    private void UpdateDisplayProperties()
    {
        GameScore = ScoringEngine.FormatGameScore(MatchState.CurrentGame);
        ServerDisplay = ScoringEngine.GetServerDisplay(MatchState.ServeState);

        DeuceModeLabel = MatchState.Settings.DeuceMode switch
        {
            DeuceMode.Advantage => "ADV",
            DeuceMode.GoldenPoint => "GP",
            DeuceMode.KillerPoint => "KP",
            DeuceMode.StarPoint => "SP",
            _ => ""
        };

        IsMatchPoint = MatchRules.IsMatchPoint(MatchState);
        IsSetPoint = MatchRules.IsSetPoint(MatchState);
        IsKillerPoint = MatchRules.IsKillerPoint(MatchState.CurrentGame, MatchState.Settings.DeuceMode);
        IsStarPoint = MatchRules.IsStarPoint(MatchState.CurrentGame, MatchState.Settings.DeuceMode);

        IsTiebreak = MatchState.CurrentGame.IsTiebreak;
        TiebreakScore = IsTiebreak
            ? $"({MatchState.CurrentGame.TiebreakPointsA}-{MatchState.CurrentGame.TiebreakPointsB})"
            : string.Empty;

        IsMatchCompleted = MatchState.Status == MatchStatus.Completed;

        if (IsMatchCompleted && MatchState.Winner != null)
        {
            var winningTeam = MatchState.Winner == Team.A ? MatchState.TeamA : MatchState.TeamB;
            WinnerDisplay = $"{winningTeam.DisplayName} WIN!";
        }
    }
}
#endif
