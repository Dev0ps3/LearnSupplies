using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace LearnSupplies.ViewModels;

public partial class AppShellViewModel : ObservableObject
{
    [RelayCommand]
    private async Task Logout()
    {
        // This clears the navigation stack and returns to Node A
        await Shell.Current.GoToAsync("//LoginPage");
    }
}