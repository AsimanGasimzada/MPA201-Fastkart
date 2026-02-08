using AutoMapper;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels.MessageViewModels;

namespace MPA201_Fastkart.Profiles;

public class MessageProfile : Profile
{
    public MessageProfile()
    {
        CreateMap<Message, MessageCreateVM>().ReverseMap();
        CreateMap<Message, MessageGetVM>().ForMember(x => x.AppUserFullName, x => x.MapFrom(x => x.AppUser.FullName)).ReverseMap();
    }
}