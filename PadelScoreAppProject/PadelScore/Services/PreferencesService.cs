#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.Models;

namespace PadelScore.Services;

public class PreferencesService
{
    private const string DefaultDeuceModeKey = "default_deuce_mode";
    private const string DefaultMatchFormatKey = "default_match_format";
    private const string ThemeKey = "theme";
    private const string HapticFeedbackKey = "haptic_feedback";

    public DeuceMode DefaultDeuceMode
    {
        get
        {
            var value = Preferences.Default.Get(DefaultDeuceModeKey, nameof(DeuceMode.Advantage));
            return Enum.TryParse<DeuceMode>(value, out var mode) ? mode : DeuceMode.Advantage;
        }
        set => Preferences.Default.Set(DefaultDeuceModeKey, value.ToString());
    }

    public MatchFormat DefaultMatchFormat
    {
        get
        {
            var value = Preferences.Default.Get(DefaultMatchFormatKey, nameof(MatchFormat.ThreeSets));
            return Enum.TryParse<MatchFormat>(value, out var format) ? format : MatchFormat.ThreeSets;
        }
        set => Preferences.Default.Set(DefaultMatchFormatKey, value.ToString());
    }

    public string Theme
    {
        get => Preferences.Default.Get(ThemeKey, "System");
        set => Preferences.Default.Set(ThemeKey, value);
    }

    public bool HapticFeedbackEnabled
    {
        get => Preferences.Default.Get(HapticFeedbackKey, true);
        set => Preferences.Default.Set(HapticFeedbackKey, value);
    }

}
#endif
