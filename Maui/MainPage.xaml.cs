using Maui.ViewModels;

namespace Maui;

public partial class MainPage : TabbedPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
