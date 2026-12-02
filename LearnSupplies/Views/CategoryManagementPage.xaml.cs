using LearnSupplies.ViewModels;

namespace LearnSupplies.Views;

public partial class CategoryManagementPage : ContentPage
{
    // You must add 'CategoryViewModel viewModel' inside these parentheses
    public CategoryManagementPage(CategoryViewModel viewModel)
    {
        InitializeComponent();

        // Now 'viewModel' exists, so this line will work
        BindingContext = viewModel;
    }
}