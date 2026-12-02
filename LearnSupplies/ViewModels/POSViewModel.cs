using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using LearnSupplies.Models;

namespace LearnSupplies.ViewModels;

public partial class POSViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Product> _products;

    [ObservableProperty]
    private ObservableCollection<Product> _cart = new();

    public POSViewModel()
    {
        // Mock data for Learn Supplies
        Products = new ObservableCollection<Product>
        {
            new Product { Name = "Notebook", Price = 2.50m, Category = "Stationery" },
            new Product { Name = "HB Pencil", Price = 0.50m, Category = "Writing" },
            new Product { Name = "Generic Item", Price = 1.00m, Category = "" } // Missing category for Node J
        };
    }

    [RelayCommand]
    private async Task AddToCart(Product product)
    {
        // Node J: Item Category Missing?
        if (!product.HasCategory)
        {
            // Node K: Quick-Add Category Button
            await Shell.Current.DisplayAlert("Node J Triggered", "This item has no category. Please use Quick-Add.", "OK");
            return;
        }

        Cart.Add(product); // Node I: Add to Cart
    }

    [RelayCommand]
    private async Task Checkout()
    {
        // Node L & M
        await Shell.Current.DisplayAlert("Success", "Inventory Updated & Receipt Printed!", "OK");
        Cart.Clear();
    }

    [RelayCommand]
    private async Task Logout() => await Shell.Current.GoToAsync("//LoginPage");
}