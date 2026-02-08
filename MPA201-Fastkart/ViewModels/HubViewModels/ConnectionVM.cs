namespace MPA201_Fastkart.ViewModels.HubViewModels;

public class ConnectionVM
{
    public string AppUserId { get; set; } = string.Empty;
    public HashSet<string> ConnectionIds { get; set; } = [];
}
