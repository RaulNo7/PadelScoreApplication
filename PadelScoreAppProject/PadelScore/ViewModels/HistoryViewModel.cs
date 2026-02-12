#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PadelScore.Models;
using PadelScore.Services;

namespace PadelScore.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly MatchRepository _repository;
    private readonly ActiveMatchService _activeMatch;

    [ObservableProperty]
    private ObservableCollection<MatchRecord> _matches = [];

    [ObservableProperty]
    private bool _isEmpty = true;

    public HistoryViewModel(MatchRepository repository, ActiveMatchService activeMatch)
    {
        _repository = repository;
        _activeMatch = activeMatch;
    }

    [RelayCommand]
    private async Task LoadMatches()
    {
        var records = await _repository.GetAllMatchesAsync();
        Matches = new ObservableCollection<MatchRecord>(records);
        IsEmpty = Matches.Count == 0;
    }

    [RelayCommand]
    private async Task DeleteMatch(MatchRecord match)
    {
        await _repository.DeleteMatchAsync(match.Id);
        Matches.Remove(match);
        IsEmpty = Matches.Count == 0;
    }

    [RelayCommand]
    private async Task ViewMatch(MatchRecord match)
    {
        var state = await _repository.GetMatchStateAsync(match.Id);
        if (state == null) return;

        _activeMatch.CurrentMatch = state;
        await Shell.Current.GoToAsync("match");
    }

    [RelayCommand]
    private async Task NavigateToSetup()
    {
        await Shell.Current.GoToAsync("//main/setup");
    }
}
#endif
