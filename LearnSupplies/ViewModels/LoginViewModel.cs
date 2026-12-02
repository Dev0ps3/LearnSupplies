using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearnSupplies.Models;

namespace LearnSupplies.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    // These automatically create 'Username' and 'Password' properties for the View
    [ObservableProperty]
    private string _username;

    [ObservableProperty]
    private string _password;

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Error", "Please fill in all fields", "OK");
            return;
        }

        IsBusy = true;

        // Logic for Node B: Role Selection
        if (Username.ToLower() == "admin" && Password == "1234")
        {
            // Route to Node C (Admin Panel)
            await Shell.Current.GoToAsync("//AdminDashboard");
        }
        else if (Username.ToLower() == "staff" && Password == "1234")
        {
            // Route to Node D (POS Screen)
            await Shell.Current.GoToAsync("//POSScreen");
        }
        else
        {
            await Shell.Current.DisplayAlert("Access Denied", "Invalid Credentials", "OK");
        }

        IsBusy = false;
    }
}