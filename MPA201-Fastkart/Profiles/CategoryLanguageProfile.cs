using AutoMapper;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels;

namespace MPA201_Fastkart.Profiles;

public class CategoryLanguageProfile : Profile
{
    public CategoryLanguageProfile()
    {
        CreateMap<CategoryLanguage, CategoryLanguageCreateVM>().ReverseMap();
        CreateMap<CategoryLanguage, CategoryLanguageUpdateVM>().ReverseMap();
    }
}
