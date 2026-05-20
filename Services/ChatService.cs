using Blessanger.Web.Data;
using Blessanger.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blessanger.Web.Services;

/// <summary>
/// Service for chat and message operations.
/// </summary>
public class ChatService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public ChatService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    /// <summary>Gets all chats for a user ordered by last activity.</summary>
    public async Task<List<Chat>> GetUserChatsAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Chats
            .Where(c => c.Participants.Any(p => p.UserId == userId))
            .Include(c => c.Participants).ThenInclude(p => p.User)
            .Include(c => c.Messages.OrderByDescending(m => m.SentAt).Take(1))
            .OrderByDescending(c => c.LastActivity)
            .ToListAsync();
    }

    /// <summary>Gets messages for a chat, oldest first.</summary>
    public async Task<List<Message>> GetMessagesAsync(int chatId, int skip = 0, int take = 100)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Messages
            .Where(m => m.ChatId == chatId)
            .Include(m => m.Sender)
            .Include(m => m.ReplyTo).ThenInclude(r => r!.Sender)
            .Include(m => m.Reactions)
            .OrderBy(m => m.SentAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>Saves a message to DB and returns it with includes.</summary>
    public async Task<Message> SendMessageAsync(int chatId, string senderId, string content, int? replyToId = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var message = new Message
        {
            ChatId = chatId,
            SenderId = senderId,
            Content = content,
            ReplyToId = replyToId,
            SentAt = DateTime.UtcNow
        };

        db.Messages.Add(message);

        var chat = await db.Chats.FindAsync(chatId);
        if (chat != null)
            chat.LastActivity = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return await db.Messages
            .Include(m => m.Sender)
            .Include(m => m.ReplyTo).ThenInclude(r => r!.Sender)
            .Include(m => m.Reactions)
            .FirstAsync(m => m.Id == message.Id);
    }

    /// <summary>Gets or creates a direct 1:1 chat between two users.</summary>
    public async Task<Chat> GetOrCreateDirectChatAsync(string userId1, string userId2)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        // Find existing direct chat between these two users
        var existing = await db.Chats
            .Where(c => !c.IsGroup
                && c.Participants.Any(p => p.UserId == userId1)
                && c.Participants.Any(p => p.UserId == userId2)
                && c.Participants.Count() == 2)
            .Include(c => c.Participants).ThenInclude(p => p.User)
            .FirstOrDefaultAsync();

        if (existing != null)
            return existing;

        // Use navigation property so EF resolves the FK correctly
        var chat = new Chat
        {
            IsGroup = false,
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow,
            Participants = new List<ChatParticipant>
            {
                new ChatParticipant { UserId = userId1 },
                new ChatParticipant { UserId = userId2 }
            }
        };

        db.Chats.Add(chat);
        await db.SaveChangesAsync();

        return await db.Chats
            .Include(c => c.Participants).ThenInclude(p => p.User)
            .FirstAsync(c => c.Id == chat.Id);
    }

    /// <summary>Creates a group chat.</summary>
    public async Task<Chat> CreateGroupChatAsync(string creatorId, string name, List<string> memberIds)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var allMembers = memberIds.Distinct().ToList();
        if (!allMembers.Contains(creatorId))
            allMembers.Add(creatorId);

        var participants = allMembers.Select(id => new ChatParticipant
        {
            UserId = id,
            IsAdmin = id == creatorId
        }).ToList();

        var chat = new Chat
        {
            IsGroup = true,
            Name = name,
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow,
            Participants = participants
        };

        db.Chats.Add(chat);
        await db.SaveChangesAsync();
        return chat;
    }

    /// <summary>Gets unread message count for user in a chat.</summary>
    public async Task<int> GetUnreadCountAsync(int chatId, string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var participant = await db.ChatParticipants
            .FirstOrDefaultAsync(p => p.ChatId == chatId && p.UserId == userId);

        if (participant?.LastReadMessageId == null)
            return await db.Messages.CountAsync(m => m.ChatId == chatId && !m.IsDeleted);

        return await db.Messages.CountAsync(m =>
            m.ChatId == chatId && m.Id > participant.LastReadMessageId && !m.IsDeleted);
    }

    /// <summary>Marks all messages as read for a user in a chat.</summary>
    public async Task MarkAsReadAsync(int chatId, string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var lastMsg = await db.Messages
            .Where(m => m.ChatId == chatId)
            .OrderByDescending(m => m.Id)
            .FirstOrDefaultAsync();

        var participant = await db.ChatParticipants
            .FirstOrDefaultAsync(p => p.ChatId == chatId && p.UserId == userId);

        if (participant != null && lastMsg != null)
        {
            participant.LastReadMessageId = lastMsg.Id;
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Soft-deletes a message.</summary>
    public async Task DeleteMessageAsync(int messageId, string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var msg = await db.Messages.FindAsync(messageId);
        if (msg != null && msg.SenderId == userId)
        {
            msg.IsDeleted = true;
            msg.Content = "";
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Edits a message's content.</summary>
    public async Task<bool> EditMessageAsync(int messageId, string userId, string newContent)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var msg = await db.Messages.FindAsync(messageId);
        if (msg == null || msg.SenderId != userId) return false;
        msg.Content = newContent;
        msg.IsEdited = true;
        await db.SaveChangesAsync();
        return true;
    }

    /// <summary>Gets a chat by id with participants.</summary>
    public async Task<Chat?> GetChatAsync(int chatId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Chats
            .Include(c => c.Participants).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(c => c.Id == chatId);
    }
}
