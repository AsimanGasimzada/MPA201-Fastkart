using AspNetCoreGeneratedDocument;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MPA201_Fastkart.Contexts;
using MPA201_Fastkart.Helpers;
using MPA201_Fastkart.Hubs;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.ViewModels.ChatViewModels;
using MPA201_Fastkart.ViewModels.MessageViewModels;
using System.Threading.Tasks;

namespace MPA201_Fastkart.Controllers;
[Authorize]
public class ChatController(AppDbContext _context, UserManager<AppUser> _userManager, IMapper _mapper, IHubContext<ChatHub> _hubContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var loggedUser = await _userManager.GetUserAsync(User);

        if (loggedUser is null)
            return Unauthorized();


        //1,2,3
        var appUserChatIds = await _context.AppUserChats.Where(x => x.AppUserId == loggedUser.Id).Select(x => x.ChatId).ToListAsync();


        var chats = await _context.Chats.Where(x => appUserChatIds.Contains(x.Id))
            .Include(x => x.Messages)
            .Include(x => x.AppUserChats)
            .ThenInclude(x => x.AppUser)
            .ToListAsync();

        var vms = _mapper.Map<List<ChatGetVM>>(chats);

        return View(vms);
    }


    public async Task<IActionResult> SendMessage(MessageCreateVM vm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var loggedUser = await _userManager.GetUserAsync(User);

        if (loggedUser is null)
            return Unauthorized();

        var isExistAppUserChat = await _context.AppUserChats
            .AnyAsync(x => x.AppUserId == loggedUser.Id && x.ChatId == vm.ChatId);

        if (!isExistAppUserChat)
            return Forbid();


        var message = _mapper.Map<Message>(vm);
        message.AppUserId = loggedUser.Id;


        await _context.Messages.AddAsync(message);
        await _context.SaveChangesAsync();

        var resultVM = _mapper.Map<MessageGetVM>(message);


        var otherUserIds = await _context.AppUserChats
            .Where(x => x.ChatId == message.ChatId && x.AppUserId != loggedUser.Id)
            .Select(x => x.AppUserId).ToListAsync();

        foreach (var userId in otherUserIds)
        {
            var userConnection = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == userId);

            if (userConnection is not null)
            {
                foreach (var connectionId in userConnection.ConnectionIds)
                {
                    await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveMessage", resultVM);
                }
            }
        }


        return PartialView("_messagePartialView", resultVM);
    }


    public async Task<IActionResult> DeleteMessage(int id)
    {
        var loggedUser = await _userManager.GetUserAsync(User);

        if (loggedUser is null)
            return Unauthorized();

        var message = await _context.Messages.FindAsync(id);

        if (message is null)
            return NotFound();


        if (message.AppUserId != loggedUser.Id)
        {
            var appUserChat = await _context.AppUserChats
                .FirstOrDefaultAsync(x => x.AppUserId == loggedUser.Id && x.ChatId == message.ChatId);

            if (appUserChat is null)
                return Forbid();

            if (appUserChat.IsAdmin == false)
                return Forbid();
        }

        _context.Messages.Remove(message);
        await _context.SaveChangesAsync();

        return Ok("Success");
    }
}

