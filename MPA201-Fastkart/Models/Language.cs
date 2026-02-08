using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class Language : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public ICollection<CategoryLanguage> CategoryLanguages { get; set; } = [];
    public ICollection<ProductLanguage> ProductLanguages { get; set; } = [];
}
