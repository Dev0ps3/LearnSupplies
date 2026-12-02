using LearnSupplies.Views;
using LearnSupplies.ViewModels; // Add this line!

namespace LearnSupplies;

public partial class AppShell : Shell
{
    public AppShell(AppShellViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        Routing.RegisterRoute("CategoryManagementPage", typeof(CategoryManagementPage));
        Routing.RegisterRoute("ProductManagementPage", typeof(ProductManagementPage));
        Routing.RegisterRoute("ReportsPage", typeof(ReportsPage));
    }
}