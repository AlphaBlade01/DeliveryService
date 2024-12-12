namespace Server.Logic.Conversation.Model;

public class Message
{
    public required int ConversationId { get; set; }
    public required string Content { get; set; }
}
