namespace Blessanger.Web.Data.Entities;

/// <summary>
/// Contact/friend relationship between two users.
/// </summary>
public class Contact
{
    public int Id { get; set; }

    public string InitiatorId { get; set; } = string.Empty;
    public AppUser Initiator { get; set; } = null!;

    public string TargetId { get; set; } = string.Empty;
    public AppUser Target { get; set; } = null!;

    public ContactStatus Status { get; set; } = ContactStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum ContactStatus
{
    Pending,
    Accepted,
    Blocked
}

/// <summary>
/// Emoji reaction on a message.
/// </summary>
public class MessageReaction
{
    public int Id { get; set; }

    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    /// <summary>Gets or sets emoji character(s).</summary>
    public string Emoji { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
