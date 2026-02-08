using AutoMapper;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels.ChatViewModels;

namespace MPA201_Fastkart.Profiles;

public class ChatProfile : Profile
{
    public ChatProfile()
    {
        CreateMap<Chat, ChatGetVM>().ReverseMap();
    }
}
