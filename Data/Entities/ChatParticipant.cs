namespace Blessanger.Web.Data.Entities;

/// <summary>
/// N:N join entity between AppUser and Chat.
/// </summary>
public class ChatParticipant
{
    public int ChatId { get; set; }
    public Chat Chat { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    /// <summary>Gets or sets when the user joined.</summary>
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets whether this user is an admin of the group.</summary>
    public bool IsAdmin { get; set; } = false;

    /// <summary>Gets or sets last read message id.</summary>
    public int? LastReadMessageId { get; set; }
}
