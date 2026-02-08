using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class AppUserChat : BaseEntity
{
    public Chat Chat { get; set; } = null!;
    public int ChatId { get; set; }

    public AppUser AppUser { get; set; } = null!;
    public string AppUserId { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}
