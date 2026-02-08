using AutoMapper;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels;

namespace MPA201_Fastkart.Profiles;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryCreateVM>().ReverseMap();
        CreateMap<Category, CategoryUpdateVM>().ReverseMap();

        CreateMap<Category, CategoryGetVM>().ForMember(x => x.Name, x => x.MapFrom(c => c.CategoryLanguages.FirstOrDefault()!.Name)).ReverseMap();
    }
}
