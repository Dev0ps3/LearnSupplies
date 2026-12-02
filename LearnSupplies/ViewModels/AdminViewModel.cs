using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace LearnSupplies.ViewModels;

public partial class AdminViewModel : ObservableObject
{
    [RelayCommand]
    private async Task Logout()
    {
        // The "//" tells Shell to forget the previous navigation history 
        // and make the Login page the new starting point.
        await Shell.Current.GoToAsync("//LoginPage");
    }

    [RelayCommand]
    private async Task NavigateToCategories()
        => await Shell.Current.GoToAsync("CategoryManagementPage"); // Node E

    [RelayCommand]
    private async Task NavigateToProducts()
        => await Shell.Current.GoToAsync("ProductManagementPage"); // Node F

    [RelayCommand]
    private async Task NavigateToReports()
        => await Shell.Current.GoToAsync("ReportsPage"); // Node G
}