using Microsoft.AspNetCore.SignalR;
using MPA201_Fastkart.Helpers;
using MPA201_Fastkart.ViewModels.HubViewModels;
using MPA201_Fastkart.ViewModels.MessageViewModels;
using System.Security.Claims;

namespace MPA201_Fastkart.Hubs;

public class ChatHub : Hub
{


    public async Task SendMessage(MessageGetVM vm)
    {
        await Clients.All.SendAsync("ReceiveMessage", vm);
    }
    public override Task OnConnectedAsync()
    {

        var loggedUserId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "undefined";//get logged user id


        var existConnection = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == loggedUserId);

        if (existConnection is not null)
        {
            existConnection.ConnectionIds.Add(Context.ConnectionId);
        }
        else
        {
            ConnectionVM vm = new()
            {
                AppUserId = loggedUserId,
                ConnectionIds = new HashSet<string> { Context.ConnectionId }
            };

            HubHelper.ChatConnections.Add(vm);
        }

        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var loggedUserId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "undefined";//get logged user id


        var existConnection = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == loggedUserId);

        if (existConnection is not null)
            existConnection.ConnectionIds.Remove(Context.ConnectionId);


        return base.OnDisconnectedAsync(exception);
    }
}
