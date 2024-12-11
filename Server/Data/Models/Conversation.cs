using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

public class Conversation
{
    [Key]
    public int ConversationId { get; set; }
    public int CustomerId { get; set; }
    public int DriverId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; }
    [ForeignKey(nameof(DriverId))]
    public Driver Driver { get; set; }
}
