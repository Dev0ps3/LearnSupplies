using LearnSupplies.ViewModels;

namespace LearnSupplies.Views;

public partial class POSPage : ContentPage
{
    public POSPage(POSViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}