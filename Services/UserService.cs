using Blessanger.Web.Data;
using Blessanger.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blessanger.Web.Services;

/// <summary>
/// Service for user-related operations.
/// </summary>
public class UserService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public UserService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    /// <summary>Searches users by username or display name.</summary>
    public async Task<List<AppUser>> SearchUsersAsync(string query, string excludeUserId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var q = query.ToLower();
        return await db.Users
            .Where(u => u.Id != excludeUserId &&
                (u.UserName!.ToLower().Contains(q) || u.DisplayName.ToLower().Contains(q)))
            .Take(20)
            .ToListAsync();
    }

    /// <summary>Gets user by id.</summary>
    public async Task<AppUser?> GetUserAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Users.FindAsync(userId);
    }

    /// <summary>Updates user online status.</summary>
    public async Task SetOnlineStatusAsync(string userId, bool isOnline)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.Users.FindAsync(userId);
        if (user != null)
        {
            user.IsOnline = isOnline;
            user.LastSeen = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Updates user profile.</summary>
    public async Task UpdateProfileAsync(string userId, string displayName, string status)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.Users.FindAsync(userId);
        if (user != null)
        {
            user.DisplayName = displayName;
            user.Status = status;
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Gets all users except the given one.</summary>
    public async Task<List<AppUser>> GetAllUsersAsync(string excludeUserId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Users
            .Where(u => u.Id != excludeUserId)
            .OrderBy(u => u.DisplayName)
            .ToListAsync();
    }
}
