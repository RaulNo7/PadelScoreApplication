#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.Models;

namespace PadelScore.Services;

public class ActiveMatchService
{
    public MatchState? CurrentMatch { get; set; }
}
#endif
