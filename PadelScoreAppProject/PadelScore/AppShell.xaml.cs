using PadelScore.Views;

namespace PadelScore;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("match", typeof(ScoreboardPage));
	}
}
