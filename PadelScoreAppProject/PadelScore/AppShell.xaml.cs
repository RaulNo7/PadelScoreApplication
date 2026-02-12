using PadelScore.Services;
using PadelScore.Views;

namespace PadelScore;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("match", typeof(ScoreboardPage));
		Navigated += OnShellNavigated;
	}

	private async void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
	{
		if (e.Source is ShellNavigationSource.ShellSectionChanged or ShellNavigationSource.ShellContentChanged)
		{
			// When switching tabs, pop any pushed pages (e.g. the match scoreboard)
			if (Current.Navigation.NavigationStack.Count > 1)
			{
				var activeMatch = Current.Handler?.MauiContext?.Services.GetService<ActiveMatchService>();
				if (activeMatch != null)
					activeMatch.CurrentMatch = null;

				await Current.Navigation.PopToRootAsync(false);
			}
		}
	}
}
