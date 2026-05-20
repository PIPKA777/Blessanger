using Microsoft.AspNetCore.Identity;

namespace Blessanger.Web.Data.Entities;

/// <summary>
/// Application user entity extending ASP.NET Core Identity.
/// </summary>
public class AppUser : IdentityUser
{
    /// <summary>Gets or sets display name shown in chats.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets optional avatar URL.</summary>
    public string? AvatarUrl { get; set; }

    /// <summary>Gets or sets user status text.</summary>
    public string Status { get; set; } = "Hey, I'm using Blessanger!";

    /// <summary>Gets or sets last seen timestamp (UTC).</summary>
    public DateTime LastSeen { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets whether user is currently online.</summary>
    public bool IsOnline { get; set; } = false;

    /// <summary>Gets or sets account creation date.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<ChatParticipant> ChatParticipants { get; set; } = new List<ChatParticipant>();
    public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public ICollection<Contact> ContactsInitiated { get; set; } = new List<Contact>();
    public ICollection<Contact> ContactsReceived { get; set; } = new List<Contact>();
}
