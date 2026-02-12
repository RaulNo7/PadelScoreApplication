#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.Models;
using PadelScore.ViewModels;

namespace PadelScore.Views;

public partial class MatchSetupPage : ContentPage
{
    private readonly MatchSetupViewModel _vm;

    public MatchSetupPage(MatchSetupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FormatThreeSets.IsChecked = _vm.SelectedMatchFormat == MatchFormat.ThreeSets;
        FormatMaxi.IsChecked = _vm.SelectedMatchFormat == MatchFormat.Maxi;
        DeuceAdvantage.IsChecked = _vm.SelectedDeuceMode == DeuceMode.Advantage;
        DeuceGoldenPoint.IsChecked = _vm.SelectedDeuceMode == DeuceMode.GoldenPoint;
        DeuceKillerPoint.IsChecked = _vm.SelectedDeuceMode == DeuceMode.KillerPoint;
        DeuceStarPoint.IsChecked = _vm.SelectedDeuceMode == DeuceMode.StarPoint;
    }

    private void OnMatchFormatChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.SelectedMatchFormat = rb.Content?.ToString() == "Maxi"
                ? MatchFormat.Maxi
                : MatchFormat.ThreeSets;
        }
    }

    private void OnDeuceModeChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.SelectedDeuceMode = rb.Content?.ToString() switch
            {
                "Golden Point" => DeuceMode.GoldenPoint,
                "Killer Point" => DeuceMode.KillerPoint,
                "Star Point" => DeuceMode.StarPoint,
                _ => DeuceMode.Advantage
            };
        }
    }

    private void OnServingTeamChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.FirstServingTeam = rb.Content?.ToString() == "Team B" ? Team.B : Team.A;
        }
    }

    private void OnFirstServerChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.FirstServerIndex = rb == ServerPlayer2 ? 1 : 0;
        }
    }
}
#endif
