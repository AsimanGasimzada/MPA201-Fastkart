using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class Chat : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public ICollection<AppUserChat> AppUserChats { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
