#if !NET10_0_OR_GREATER || ANDROID || IOS || MACCATALYST || WINDOWS
using PadelScore.ViewModels;

namespace PadelScore.Views;

public partial class MatchHistoryPage : ContentPage
{
    private readonly HistoryViewModel _vm;

    public MatchHistoryPage(HistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadMatchesCommand.ExecuteAsync(null);
    }
}
#endif
