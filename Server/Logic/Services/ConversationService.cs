using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Logic.Conversation.Model;
using System.Collections.Concurrent;

namespace Server.Logic.Services;

public class ConversationService
{
    private DeliveryServiceContext deliveryServiceContext;
    private HttpClient httpClient = new();
    private ConcurrentDictionary<int, Webhook> connectedUsers = [];

    public ConversationService(DeliveryServiceContext deliveryServiceContext)
    {
        this.deliveryServiceContext = deliveryServiceContext;
    }

    public void Connect(int userId, Webhook webhook)
    {
        connectedUsers[userId] = webhook;
    }

    public async Task SendMessage(int userId, Message message)
    {
        // Fetch conversation from server, to get recipient ID
        string query = $"SELECT * FROM \"Conversations\" WHERE \"ConversationId\" = {message.ConversationId}";
        Data.Models.Conversation? conversation = await deliveryServiceContext.Conversations
            .FromSqlRaw(query)
            .FirstOrDefaultAsync();

        // Send to correct recipient based on sender's id & make sure conversation exists
        if (conversation == null) return;
        if (conversation.CustomerUserId == userId)
            await SendToRecipient(conversation.DriverUserId, message);
        else
            await SendToRecipient(conversation.CustomerUserId, message);
    }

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

    public void Disconnect(int userId)
    {
        connectedUsers.TryRemove(userId, out _);
    }
}
