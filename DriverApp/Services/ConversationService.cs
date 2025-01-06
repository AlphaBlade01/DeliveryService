using DriverApp.Models;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;






#if ANDROID
using Android.App;
using Android.Net.Wifi;
#endif

namespace DriverApp.Services;

public class ConversationService
{
    private const string GET_CONVERSATIONS_ENDPOINT = "conversation/getconversations";
    private const string CONNECT_CONVERSATION_ENDPOINT = "conversation/connect";
    private const string DISCONNECT_CONVERSATION_ENDPOINT = "conversation/disconnect";
    private const string SEND_MESSAGE_ENDPOINT = "conversation/sendmessage";
    private const string GET_MESSAGES_ENDPOINT = "conversation/getmessages";
    private const int LISTENER_PORT = 1020;
    private AppState appState;
    private HttpListener listener = new();

    delegate void MessageReceivedEventHandler(object sender, MessageUpdate e);
    event MessageReceivedEventHandler MessageReceived;

    public ConversationService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task<List<Conversation>> GetConversations()
    {
        // Send authenticated request to get conversations endpoint
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        int userId = appState.AuthenticatedUser.Id;
        var response = await client.GetAsync(AppState.API_BASE_URL + GET_CONVERSATIONS_ENDPOINT);
        // Cast response to a list of conversations
        var content = await response.Content.ReadFromJsonAsync<List<ConversationEntity>>();

        List<Conversation> conversations = [];
        foreach(ConversationEntity entity in content ?? [])
        {
            // Fetch conversation messages from endpoint
            var msgResponse = await client.GetAsync($"{AppState.API_BASE_URL}{GET_MESSAGES_ENDPOINT}?conversationId={entity.ConversationId}");
            var messages = await msgResponse.Content.ReadFromJsonAsync<List<Message>>();
            // Create conversation object & add to list of conversations
            messages?.ForEach(m => m.SenderName = (m.SenderId == userId) ? "You" : entity.CustomerUser.Name);
            conversations.Add(new()
            {
                Id = entity.ConversationId,
                RecipientId = entity.CustomerUserId, // Change for driver app
                RecipientName = entity.CustomerUser.Name, // Change for driver app
                OrderIds = appState.Orders
                                   .Where(o => o.CustomerId == entity.CustomerId)
                                   .Select(o => o.Id).ToList(),
                Messages = new(messages?.ToList() ?? [])
            });
            
        }

        return conversations;
    }

    private async Task StartListener()
    {
        // Start listener
        listener.Start();

        // Wait until a response is received from the server
        HttpListenerContext context;
        do
        {
            context = listener.GetContext();
        } while (context == null);
        _ = Task.Run(StartListener); // Restart listener while handling response

        // Read message update from server
        using StreamReader reader = new(context.Request.InputStream);
        string rawResponse = reader.ReadToEnd();
        MessageUpdate? message = JsonSerializer.Deserialize<MessageUpdate>(rawResponse);
        if (message == null) return;

        // Fire event with received message
        MessageReceived.Invoke(this, message);
    }

    private string GetListenerUrl()
    {
#if ANDROID
        WifiManager wifiManager = (WifiManager)Android.App.Application.Context.GetSystemService(Service.WifiService);
        byte[] ipAddress = BitConverter.GetBytes(wifiManager.ConnectionInfo.IpAddress);
        return $"http://{new IPAddress(ipAddress)}:{LISTENER_PORT}/";
#else
        return "";
#endif
    }

    public async Task Connect(int id)
    {
        // Send authenticated request to connect endpoint, passing through the webhook URL
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        string listenerUrl = GetListenerUrl();
        HttpContent content = JsonContent.Create(new { CallbackUrl = listenerUrl });
        _ = client.PostAsync(AppState.API_BASE_URL + CONNECT_CONVERSATION_ENDPOINT + $"?id={id}", content);

        // Start listening on webhook for responses from the server
        listener.Prefixes.Add(listenerUrl);
        _ = Task.Run(StartListener);
    }

    public async Task Disconnect()
    {
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        await client.PostAsync(AppState.API_BASE_URL + DISCONNECT_CONVERSATION_ENDPOINT, null);
        listener.Stop();
    }

    public async Task Send(int conversationId, string message)
    {
        // Fetch authenticated client & form payload for request
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpContent content = JsonContent.Create(new
        {
            ConversationId = conversationId,
            Content = message
        });
        // Send HTTP request to server
        await client.PostAsync(AppState.API_BASE_URL + SEND_MESSAGE_ENDPOINT, content);
    }
}
