using LearnSupplies.ViewModels;

namespace LearnSupplies.Views;

public partial class AdminPage : ContentPage
{
    // We "Inject" the ViewModel here
    public AdminPage(AdminViewModel viewModel)
    {
        InitializeComponent();

        // This connects the UI (XAML) to the logic (ViewModel)
        BindingContext = viewModel;
    }
}