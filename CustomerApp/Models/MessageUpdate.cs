namespace CustomerApp.Models;

public class MessageUpdate
{
    public required int ConversationId { get; set; }
    public required string Content { get; set; }
}
