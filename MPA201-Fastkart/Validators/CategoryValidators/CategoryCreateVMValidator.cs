using FluentValidation;
using MPA201_Fastkart.Validators.CategoryLanguageValidators;
using MPA201_Fastkart.ViewModels;

namespace MPA201_Fastkart.Validators.CategoryValidators;

public class CategoryCreateVMValidator : AbstractValidator<CategoryCreateVM>
{
    public CategoryCreateVMValidator()
    {
        RuleForEach(x => x.CategoryLanguages).SetValidator(new CategoryLanguageCreateVMValidator());
    }
}
