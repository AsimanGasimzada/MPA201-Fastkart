using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class ProductLanguage : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string LanguageCode { get; set; } = null!;
    public Language Language { get; set; } = null!;

}