using System.Text.Json;
using PadelScore.Models;
using SQLite;

namespace PadelScore.Services;

public class MatchRepository
{
    private readonly SQLiteAsyncConnection _db;

    public MatchRepository(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<MatchRecord>().Wait();
    }

    public async Task SaveMatchAsync(MatchState state)
    {
        var record = ToRecord(state);
        var existing = await _db.FindAsync<MatchRecord>(record.Id);
        if (existing != null)
            await _db.UpdateAsync(record);
        else
            await _db.InsertAsync(record);
    }

    public async Task<List<MatchRecord>> GetAllMatchesAsync()
    {
        return await _db.Table<MatchRecord>()
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<MatchState?> GetMatchStateAsync(string id)
    {
        var record = await _db.FindAsync<MatchRecord>(id);
        if (record == null) return null;
        return FromRecord(record);
    }

    public async Task DeleteMatchAsync(string id)
    {
        await _db.DeleteAsync<MatchRecord>(id);
    }

    private static MatchRecord ToRecord(MatchState state)
    {
        var setScores = string.Join(", ",
            state.Sets
                .Where(s => s.Winner != null || s.GamesA > 0 || s.GamesB > 0)
                .Select(s =>
                {
                    var score = $"{s.GamesA}-{s.GamesB}";
                    if (s.TiebreakPointsA.HasValue)
                        score += $"({s.TiebreakPointsA}-{s.TiebreakPointsB})";
                    return score;
                }));

        return new MatchRecord
        {
            Id = state.Id.ToString(),
            TeamAPlayer1 = state.TeamA.Player1.Name,
            TeamAPlayer2 = state.TeamA.Player2.Name,
            TeamBPlayer1 = state.TeamB.Player1.Name,
            TeamBPlayer2 = state.TeamB.Player2.Name,
            SetScores = setScores,
            DeuceMode = state.Settings.DeuceMode.ToString(),
            Winner = state.Winner?.ToString() ?? "",
            Status = state.Status.ToString(),
            MatchStateJson = JsonSerializer.Serialize(state),
            CreatedAt = state.CreatedAt,
            CompletedAt = state.CompletedAt
        };
    }

    private static MatchState? FromRecord(MatchRecord record)
    {
        try
        {
            return JsonSerializer.Deserialize<MatchState>(record.MatchStateJson);
        }
        catch
        {
            return null;
        }
    }
}
