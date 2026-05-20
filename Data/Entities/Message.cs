namespace Blessanger.Web.Data.Entities;

/// <summary>
/// Chat message entity.
/// </summary>
public class Message
{
    /// <summary>Gets or sets unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets message text content.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Gets or sets message type.</summary>
    public MessageType Type { get; set; } = MessageType.Text;

    /// <summary>Gets or sets optional file/image URL for media messages.</summary>
    public string? MediaUrl { get; set; }

    /// <summary>Gets or sets send timestamp.</summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets whether message was edited.</summary>
    public bool IsEdited { get; set; } = false;

    /// <summary>Gets or sets whether message was deleted.</summary>
    public bool IsDeleted { get; set; } = false;

    // FK
    public int ChatId { get; set; }
    public Chat Chat { get; set; } = null!;

    public string SenderId { get; set; } = string.Empty;
    public AppUser Sender { get; set; } = null!;

    /// <summary>Gets or sets reply-to message id.</summary>
    public int? ReplyToId { get; set; }
    public Message? ReplyTo { get; set; }

    public ICollection<MessageReaction> Reactions { get; set; } = new List<MessageReaction>();
}

public enum MessageType
{
    Text,
    Image,
    File,
    System
}
