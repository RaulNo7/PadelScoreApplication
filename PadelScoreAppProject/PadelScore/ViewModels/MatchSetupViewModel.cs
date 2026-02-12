#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PadelScore.Engine;
using PadelScore.Models;
using PadelScore.Services;

namespace PadelScore.ViewModels;

public partial class MatchSetupViewModel : ObservableObject
{
    private readonly MatchRepository _repository;
    private readonly PreferencesService _preferences;
    private readonly ActiveMatchService _activeMatch;

    [ObservableProperty]
    private string _teamAPlayer1Name = string.Empty;

    [ObservableProperty]
    private string _teamAPlayer2Name = string.Empty;

    [ObservableProperty]
    private string _teamBPlayer1Name = string.Empty;

    [ObservableProperty]
    private string _teamBPlayer2Name = string.Empty;

    [ObservableProperty]
    private MatchFormat _selectedMatchFormat = MatchFormat.ThreeSets;

    [ObservableProperty]
    private DeuceMode _selectedDeuceMode = DeuceMode.Advantage;

    [ObservableProperty]
    private Team _firstServingTeam = Team.A;

    [ObservableProperty]
    private int _firstServerIndex; // 0 = Player1, 1 = Player2 of serving team

    [ObservableProperty]
    private bool _canStartMatch;

    public MatchSetupViewModel(MatchRepository repository, PreferencesService preferences, ActiveMatchService activeMatch)
    {
        _repository = repository;
        _preferences = preferences;
        _activeMatch = activeMatch;
        _selectedDeuceMode = _preferences.DefaultDeuceMode;
        _selectedMatchFormat = _preferences.DefaultMatchFormat;
    }

    partial void OnTeamAPlayer1NameChanged(string value) => ValidateForm();
    partial void OnTeamAPlayer2NameChanged(string value) => ValidateForm();
    partial void OnTeamBPlayer1NameChanged(string value) => ValidateForm();
    partial void OnTeamBPlayer2NameChanged(string value) => ValidateForm();

    private void ValidateForm()
    {
        CanStartMatch = !string.IsNullOrWhiteSpace(TeamAPlayer1Name)
            && !string.IsNullOrWhiteSpace(TeamAPlayer2Name)
            && !string.IsNullOrWhiteSpace(TeamBPlayer1Name)
            && !string.IsNullOrWhiteSpace(TeamBPlayer2Name);
    }

    [RelayCommand]
    private async Task StartMatch()
    {
        if (!CanStartMatch) return;

        var a1 = new PlayerInfo(TeamAPlayer1Name.Trim());
        var a2 = new PlayerInfo(TeamAPlayer2Name.Trim());
        var b1 = new PlayerInfo(TeamBPlayer1Name.Trim());
        var b2 = new PlayerInfo(TeamBPlayer2Name.Trim());

        var firstServer = FirstServingTeam == Team.A
            ? (FirstServerIndex == 0 ? a1 : a2)
            : (FirstServerIndex == 0 ? b1 : b2);

        var settings = new MatchSettings
        {
            DeuceMode = SelectedDeuceMode,
            SetsToWin = 2,
            MatchFormat = SelectedMatchFormat
        };

        var match = ScoringEngine.CreateMatch(a1, a2, b1, b2, settings, FirstServingTeam, firstServer);
        await _repository.SaveMatchAsync(match);

        _activeMatch.CurrentMatch = match;
        await Shell.Current.GoToAsync("match");
    }
}
#endif
