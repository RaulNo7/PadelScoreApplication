#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.Models;
using PadelScore.ViewModels;

namespace PadelScore.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _vm;

    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadRadioButtonStates();
    }

    private void LoadRadioButtonStates()
    {
        // Match format
        FormatThreeSets.IsChecked = _vm.DefaultMatchFormat == MatchFormat.ThreeSets;
        FormatMaxi.IsChecked = _vm.DefaultMatchFormat == MatchFormat.Maxi;

        // Deuce mode
        DeuceAdvantage.IsChecked = _vm.DefaultDeuceMode == DeuceMode.Advantage;
        DeuceGoldenPoint.IsChecked = _vm.DefaultDeuceMode == DeuceMode.GoldenPoint;
        DeuceKillerPoint.IsChecked = _vm.DefaultDeuceMode == DeuceMode.KillerPoint;
        DeuceStarPoint.IsChecked = _vm.DefaultDeuceMode == DeuceMode.StarPoint;

        // Theme
        ThemeLight.IsChecked = _vm.Theme == "Light";
        ThemeDark.IsChecked = _vm.Theme == "Dark";
        ThemeSystem.IsChecked = _vm.Theme == "System";
    }

    private void OnDefaultMatchFormatChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.DefaultMatchFormat = rb.Content?.ToString() == "Maxi"
                ? MatchFormat.Maxi
                : MatchFormat.ThreeSets;
        }
    }

    private void OnDefaultDeuceModeChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.DefaultDeuceMode = rb.Content?.ToString() switch
            {
                "Golden Point" => DeuceMode.GoldenPoint,
                "Killer Point" => DeuceMode.KillerPoint,
                "Star Point" => DeuceMode.StarPoint,
                _ => DeuceMode.Advantage
            };
        }
    }

    private void OnThemeChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton rb && e.Value)
        {
            _vm.Theme = rb.Content?.ToString() ?? "System";
        }
    }
}
#endif
