using LearnSupplies.Models;

namespace LearnSupplies.Services;

public class DatabaseService
{
    // This acts as a temporary "Brain" for the app while the real DB is being built
    private List<Category> _mockCategories = new()
    {
        new Category { Id = 1, Name = "Stationery" },
        new Category { Id = 2, Name = "Art Supplies" }
    };

    public async Task<List<Category>> GetCategoriesAsync()
    {
        await Task.Delay(100); // Mimics the speed of a real database
        return _mockCategories;
    }

    public async Task SaveCategoryAsync(Category category)
    {
        await Task.Delay(100);
        // Assign a temporary ID
        category.Id = _mockCategories.Count + 1;
        _mockCategories.Add(category);
    }
}