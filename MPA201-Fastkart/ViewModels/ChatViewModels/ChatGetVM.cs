using MPA201_Fastkart.ViewModels.AppUserChatViewModels;
using MPA201_Fastkart.ViewModels.MessageViewModels;

namespace MPA201_Fastkart.ViewModels.ChatViewModels;

public class ChatGetVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;

    public List<AppUserChatGetVM> AppUserChats { get; set; } = [];
    public List<MessageGetVM> Messages { get; set; } = [];
}
