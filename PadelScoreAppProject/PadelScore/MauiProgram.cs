using Microsoft.Extensions.Logging;
using PadelScore.Services;
using PadelScore.ViewModels;
using PadelScore.Views;

namespace PadelScore;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Services
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "padelscore.db3");
		builder.Services.AddSingleton(new MatchRepository(dbPath));
		builder.Services.AddSingleton<PreferencesService>();
		builder.Services.AddSingleton<ActiveMatchService>();

		// ViewModels
		builder.Services.AddTransient<MatchSetupViewModel>();
		builder.Services.AddTransient<ScoreboardViewModel>();
		builder.Services.AddTransient<HistoryViewModel>();
		builder.Services.AddTransient<SettingsViewModel>();

		// Pages
		builder.Services.AddTransient<MatchSetupPage>();
		builder.Services.AddTransient<ScoreboardPage>();
		builder.Services.AddTransient<MatchHistoryPage>();
		builder.Services.AddTransient<SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
