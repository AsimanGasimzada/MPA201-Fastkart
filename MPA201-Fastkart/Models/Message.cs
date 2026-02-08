using MPA201_Fastkart.Models.Common;

namespace MPA201_Fastkart.Models;

public class Message : BaseEntity
{
    public Chat Chat { get; set; } = null!;
    public int ChatId { get; set; }

    public AppUser AppUser { get; set; } = null!;
    public string AppUserId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? FilePath { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

}