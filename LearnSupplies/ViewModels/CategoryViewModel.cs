using Android.Webkit;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearnSupplies.Models;
using LearnSupplies.Services;
using System.Collections.ObjectModel;

namespace LearnSupplies.ViewModels;

public partial class CategoryViewModel : ObservableObject
{
    private readonly DatabaseService _dbService;

    [ObservableProperty]
    private string _categoryName;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    public CategoryViewModel(DatabaseService dbService)
    {
        _dbService = dbService;
        _ = LoadCategories(); // Fire and forget loading
    }

    [RelayCommand]
    private async Task LoadCategories()
    {
        var items = await _dbService.GetCategoriesAsync(); // You'll add this to service next
        Categories = new ObservableCollection<Category>(items);
    }

    [RelayCommand]
    private async Task AddCategory()
    {
        if (string.IsNullOrWhiteSpace(CategoryName)) return;

        var newCat = new Category { Name = CategoryName };
        await _dbService.SaveCategoryAsync(newCat);

        CategoryName = string.Empty; // Clear input
        await LoadCategories(); // Refresh list
    }
}