using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class Category : BaseEntity
{
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<CategoryLanguage> CategoryLanguages { get; set; } = [];
}
