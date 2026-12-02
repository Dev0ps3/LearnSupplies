using SQLite;

namespace LearnSupplies.Models;

public class Category
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed] // Makes searching by category name faster
    public string Name { get; set; }
}