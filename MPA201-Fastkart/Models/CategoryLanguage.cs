using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class CategoryLanguage : BaseEntity
{
    public string Name { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string LanguageCode { get; set; } = null!;
    public Language Language { get; set; } = null!;
}
