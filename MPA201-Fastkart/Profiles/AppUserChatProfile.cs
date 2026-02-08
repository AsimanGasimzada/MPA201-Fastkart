using AutoMapper;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels.AppUserChatViewModels;

namespace MPA201_Fastkart.Profiles;

public class AppUserChatProfile : Profile
{
    public AppUserChatProfile()
    {
        CreateMap<AppUserChat, AppUserChatGetVM>().ForMember(x => x.AppUserFullName, x => x.MapFrom(x => x.AppUser.FullName)).ReverseMap();
    }
}
