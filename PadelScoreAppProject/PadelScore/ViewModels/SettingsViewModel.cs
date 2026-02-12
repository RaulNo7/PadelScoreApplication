#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PadelScore.Models;
using PadelScore.Services;

namespace PadelScore.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly PreferencesService _preferences;

    [ObservableProperty]
    private DeuceMode _defaultDeuceMode;

    [ObservableProperty]
    private string _theme = "System";

    [ObservableProperty]
    private bool _hapticFeedbackEnabled;

    [ObservableProperty]
    private bool _confirmUndoOnCriticalPoints;

    public SettingsViewModel(PreferencesService preferences)
    {
        _preferences = preferences;
        LoadSettings();
    }

    private void LoadSettings()
    {
        DefaultDeuceMode = _preferences.DefaultDeuceMode;
        Theme = _preferences.Theme;
        HapticFeedbackEnabled = _preferences.HapticFeedbackEnabled;
        ConfirmUndoOnCriticalPoints = _preferences.ConfirmUndoOnCriticalPoints;
    }

    [RelayCommand]
    private async Task SaveSettings()
    {
        _preferences.DefaultDeuceMode = DefaultDeuceMode;
        _preferences.Theme = Theme;
        _preferences.HapticFeedbackEnabled = HapticFeedbackEnabled;
        _preferences.ConfirmUndoOnCriticalPoints = ConfirmUndoOnCriticalPoints;
        await Shell.Current.DisplayAlert("Settings", "Settings saved successfully!", "OK");
    }

    partial void OnDefaultDeuceModeChanged(DeuceMode value) =>
        _preferences.DefaultDeuceMode = value;

    partial void OnThemeChanged(string value)
    {
        _preferences.Theme = value;
        ApplyTheme(value);
    }

    public static void ApplyTheme(string theme)
    {
        if (Application.Current == null) return;
        Application.Current.UserAppTheme = theme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }

    partial void OnHapticFeedbackEnabledChanged(bool value) =>
        _preferences.HapticFeedbackEnabled = value;

    partial void OnConfirmUndoOnCriticalPointsChanged(bool value) =>
        _preferences.ConfirmUndoOnCriticalPoints = value;
}
#endif
