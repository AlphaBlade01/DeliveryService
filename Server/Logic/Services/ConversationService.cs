using Microsoft.EntityFrameworkCore;
using Npgsql.Replication.PgOutput.Messages;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Conversation.Model;
using System.Collections.Concurrent;
using Message = Server.Logic.Conversation.Model.Message;

namespace Server.Logic.Services;

public class ConversationService
{
    private IServiceProvider serviceProvider;
    private HttpClient httpClient = new();
    private ConcurrentDictionary<int, Webhook> connectedUsers = [];

    public ConversationService(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Save message to the database
    /// </summary>
    /// <param name="message">Message to save</param>
    private async Task SaveMessage(Data.Models.Message message)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<DeliveryServiceContext>();
        await dbContext.Messages.AddAsync(message);
        await dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Fetch conversation by id from database
    /// </summary>
    /// <param name="conversationId">Id of conversation</param>
    /// <returns>Conversation record</returns>
    private async Task<Data.Models.Conversation?> GetConversation(int conversationId)
    {
        string query = $"SELECT * FROM \"Conversations\" WHERE \"ConversationId\" = {conversationId}";
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<DeliveryServiceContext>();

        return await dbContext.Conversations.FromSqlRaw(query).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Add user to service's record of listening users
    /// </summary>
    /// <param name="userId">User's ID</param>
    /// <param name="webhook">Client webhook</param>
    public void Connect(int userId, Webhook webhook)
    {
        connectedUsers[userId] = webhook;
    }

    /// <summary>
    /// Send a message to a specified conversation
    /// </summary>
    /// <param name="userId">Sender's ID</param>
    /// <param name="message">Message to send</param>
    public async Task SendMessage(int userId, Message message)
    {
        // Fetch conversation from server, to get recipient ID
        Data.Models.Conversation? conversation = await GetConversation(message.ConversationId);

        // Send to correct recipient based on sender's id & make sure conversation exists
        if (conversation == null) return;
        if (conversation.CustomerUserId == userId)
            _ = SendToRecipient(conversation.DriverUserId, message);
        else if (conversation.DriverUserId == userId)
            _ = SendToRecipient(conversation.CustomerUserId, message);
        else return; // Sender ID not a participant of the conversation, so exit

        // Add message to Messages table in database
        Data.Models.Message newMessage = new() {
            SenderId = userId, 
            Content = message.Content, 
            ConversationId = message.ConversationId 
        };
        await SaveMessage(newMessage);
    }

    /// <summary>
    /// Send message to specified recipient
    /// </summary>
    /// <param name="recipientId">Recipient's ID</param>
    /// <param name="message">Message to send</param>
    public async Task SendToRecipient(int recipientId, Message message)
    {
        connectedUsers.TryGetValue(recipientId, out Webhook? webhook);
        if (webhook == null) return; // Recipient not connected, exit

        // Send message to recipient's webhook
        await httpClient.SendAsync(new HttpRequestMessage()
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri(webhook.CallbackUrl),
            Content = JsonContent.Create(message)
        });
    }

    /// <summary>
    /// Remove user from connected users
    /// </summary>
    /// <param name="userId">User's ID</param>
    public void Disconnect(int userId)
    {
        connectedUsers.TryRemove(userId, out _);
    }
}
