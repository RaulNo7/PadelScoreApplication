#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.Models;
using PadelScore.ViewModels;

namespace PadelScore.Views;

public partial class ScoreboardPage : ContentPage
{
    private readonly ScoreboardViewModel _vm;

    public ScoreboardPage(ScoreboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DeviceDisplay.Current.KeepScreenOn = true;
        _vm.LoadMatch();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        DeviceDisplay.Current.KeepScreenOn = false;
    }

    private async void OnServeIndicatorTapped(object? sender, TappedEventArgs e)
    {
        if (_vm.IsUndoOnlyMode) return;

        var players = new List<PlayerInfo>
        {
            _vm.MatchState.TeamA.Player1,
            _vm.MatchState.TeamA.Player2,
            _vm.MatchState.TeamB.Player1,
            _vm.MatchState.TeamB.Player2
        };

        var names = players.Select(p => p.Name).ToArray();
        var result = await DisplayActionSheet("Select Server", "Cancel", null, names);

        if (result != null && result != "Cancel")
        {
            var selected = players.First(p => p.Name == result);
            _vm.OverrideServerCommand.Execute(selected);
        }
    }

    private async void OnBackToHome(object? sender, EventArgs e)
    {
        _vm.ClearActiveMatch();
        await Shell.Current.Navigation.PopToRootAsync(false);
        await Shell.Current.GoToAsync("//main/setup");
    }
}
#endif
