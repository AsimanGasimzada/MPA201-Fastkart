using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class Product : BaseEntity
{
    public decimal Price { get; set; }
    public string ImagePath { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<ProductLanguage> ProductLanguages { get; set; } = [];
}
