namespace MPA201_Fastkart.ViewModels;

public class CategoryUpdateVM
{
    public int Id { get; set; }
    public List<CategoryLanguageUpdateVM> CategoryLanguages { get; set; } = [];
}

