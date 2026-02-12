#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using System.Globalization;
using PadelScore.Engine;
using PadelScore.Models;

namespace PadelScore.Converters;

public class MatchSummaryConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MatchState state)
            return ScoringEngine.FormatMatchSummary(state);
        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class InvertBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : value;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : value;
}
#endif
