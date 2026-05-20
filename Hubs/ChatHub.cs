using Blessanger.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Blessanger.Web.Hubs;


[Authorize]
public class ChatHub : Hub
{
    private readonly ChatService _chatService;
    private readonly UserService _userService;

    public ChatHub(ChatService chatService, UserService userService)
    {
        _chatService = chatService;
        _userService = userService;
    }

    private string? UserId => Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public override async Task OnConnectedAsync()
    {
        if (UserId != null)
        {
            await _userService.SetOnlineStatusAsync(UserId, true);
            await Clients.Others.SendAsync("UserOnline", UserId);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (UserId != null)
        {
            await _userService.SetOnlineStatusAsync(UserId, false);
            await Clients.Others.SendAsync("UserOffline", UserId);
        }
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>Joins a chat group to receive its messages.</summary>
    public async Task JoinChat(int chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"chat_{chatId}");
    }

    /// <summary>Leaves a chat group.</summary>
    public async Task LeaveChat(int chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"chat_{chatId}");
    }

    /// <summary>Saves message to DB and broadcasts to group as strongly-typed args.</summary>
    public async Task SendMessage(int chatId, string content, int? replyToId = null)
    {
        if (UserId == null) return;
        if (string.IsNullOrWhiteSpace(content)) return;

        var message = await _chatService.SendMessageAsync(chatId, UserId, content.Trim(), replyToId);

        // Broadcast strongly-typed — matches ChatWindow.razor On<> signature
        await Clients.Group($"chat_{chatId}").SendAsync(
            "ReceiveMessage",
            message.Id,
            message.Content,
            message.SenderId,
            message.SentAt,
            message.IsEdited,
            message.ReplyToId,
            message.Sender?.DisplayName ?? message.Sender?.UserName ?? "Unknown",
            message.Sender?.AvatarUrl
        );
    }

    /// <summary>Notifies others in chat that user is typing.</summary>
    public async Task Typing(int chatId, string displayName)
    {
        await Clients.OthersInGroup($"chat_{chatId}").SendAsync("UserTyping", chatId, displayName);
    }

    /// <summary>Notifies others that user stopped typing.</summary>
    public async Task StopTyping(int chatId)
    {
        await Clients.OthersInGroup($"chat_{chatId}").SendAsync("UserStopTyping", chatId);
    }
}
