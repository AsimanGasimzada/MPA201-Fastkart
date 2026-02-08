using FluentValidation;
using MPA201_Fastkart.ViewModels;

namespace MPA201_Fastkart.Validators.CategoryLanguageValidators;

public class CategoryLanguageCreateVMValidator : AbstractValidator<CategoryLanguageCreateVM>
{
    public CategoryLanguageCreateVMValidator()
    {
        RuleFor(x => x.Name).MaximumLength(128).MinimumLength(3).NotEmpty().NotNull();
        RuleFor(x => x.LanguageCode).MaximumLength(8).MinimumLength(2).NotEmpty().NotNull();
    }
}
