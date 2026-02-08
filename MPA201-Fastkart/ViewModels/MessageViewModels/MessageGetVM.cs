namespace MPA201_Fastkart.ViewModels.MessageViewModels;

public class MessageGetVM
{
    public int Id { get; set; }
    public string AppUserFullName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public string? FilePath { get; set; }
}
