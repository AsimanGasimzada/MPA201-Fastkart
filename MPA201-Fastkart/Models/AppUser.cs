using Microsoft.AspNetCore.Identity;

namespace MPA201_Fastkart.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public ICollection<AppUserChat> AppUserChats { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];


}
