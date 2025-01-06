using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

public class Message
{
    [Key]
    public int Id { get; set; }
    public int SenderId { get; set; }
    public string Content { get; set; }
    public int ConversationId { get; set; }

    [ForeignKey(nameof(SenderId))]
    public User User { get; set; }

    [ForeignKey(nameof(ConversationId))]
    public Conversation Conversation { get; set; }
}
