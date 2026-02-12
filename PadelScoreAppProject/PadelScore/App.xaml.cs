using Microsoft.Extensions.DependencyInjection;
using PadelScore.Services;
using PadelScore.ViewModels;

namespace PadelScore;

public partial class App : Application
{
	public App(PreferencesService preferences)
	{
		InitializeComponent();
		SettingsViewModel.ApplyTheme(preferences.Theme);
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}