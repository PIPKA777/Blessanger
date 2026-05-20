namespace Blessanger.Web.Data.Entities;

/// <summary>
/// Represents a chat (direct or group).
/// </summary>
public class Chat
{
    /// <summary>Gets or sets unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets chat name (used for groups).</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets chat description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets chat avatar URL.</summary>
    public string? AvatarUrl { get; set; }

    /// <summary>Gets or sets whether this is a group chat.</summary>
    public bool IsGroup { get; set; } = false;

    /// <summary>Gets or sets creation timestamp.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets last activity timestamp.</summary>
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<ChatParticipant> Participants { get; set; } = new List<ChatParticipant>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
