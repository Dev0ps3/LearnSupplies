using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnSupplies.Models;

public class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } // Node E defines this
    public decimal Price { get; set; }
    public string Image { get; set; }
    public bool HasCategory => !string.IsNullOrEmpty(Category); // Used for Node J
}
