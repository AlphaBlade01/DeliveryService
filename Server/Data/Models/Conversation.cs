using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

public class Conversation
{
    [Key]
    public int ConversationId { get; set; }
    public int CustomerUserId { get; set; }
    public int DriverUserId { get; set; }

    [ForeignKey(nameof(CustomerUserId))]
    public User CustomerUser { get; set; }
    [ForeignKey(nameof(DriverUserId))]
    public User DriverUser { get; set; }
}
