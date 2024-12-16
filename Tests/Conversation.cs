using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Tests;

public class Conversation
{
    // Base URL for API and client listeners
    private const string API_BASE_URL = "http://localhost:5206/";
    private const string TEST_BASE_URL = "http://127.0.0.1:9000/";

    // Credentials for each user
    private static readonly Dictionary<int, Login> logins = new() {
        { 1, new Login() { email = "john@doe.com", password = "abcdef" } },
        { 2, new Login() { email = "jane@doe.com", password = "uvwxyz" } },
        { 4, new Login() { email = "rexford@example.com", password = "pqrst" } },
        { 5, new Login() { email = "thelma.s@gmail.com", password = "w23idk" } },
        { 6, new Login() { email = "pat.olmo@yahoo.com", password = "47wels" } },
        { 7, new Login() { email = "brenda@protonmail.com", password = "jkadfl" } }
    };
    // Tests to run in order: (userId, conversationId)
    private static readonly List<(int, int)> tests = new()
    { (1, 1), (1, 2), (7, 3), (2, 1), (5, 3) };

    public static async Task Main()
    {
        List<Task> tasks = [];

        // Store authenticated client for each user and connect them to server
        Dictionary<int, HttpClient> userClients = [];
        foreach (int userId in logins.Keys)
        {
            HttpClient userClient = await FetchToken(userId);
            tasks.Add(Task.Run(async () => await StartListener(userId)));            
            await ConnectUser(userId, userClient);
            userClients[userId] = userClient;
        }
        Console.Write("\n");

        // Run tests in order
        foreach (var (userId, conversationId) in tests)
        {
            _ = SendMessage(userId, conversationId, userClients[userId]);
            await Task.Delay(1000); // Yield 1s before running next test
        }

        await Task.WhenAll(tasks); // Ensure program doesn't terminate
    }

    static async Task<HttpClient> FetchToken(int userId)
    {
        // Fetch access token to authenticate http client
        var httpClient = new HttpClient();
        await httpClient.PostAsync($"{API_BASE_URL}authentication/login/",
            JsonContent.Create(logins[userId]));
        return httpClient;
    }

    static async Task ConnectUser(int id, HttpClient httpClient)
    {
        // Connect user to server using their id and client
        await httpClient.PostAsync(API_BASE_URL + "conversation/connect/", JsonContent.Create(new
        {
            CallbackUrl = TEST_BASE_URL + id + "/"
        }));
    }
    
    static async Task SendMessage(int id, int conversationId, HttpClient httpClient)
    {
        // Send message from user with specified id to the specified conversation
        Console.WriteLine($"User {id} sending to: Conversation {conversationId}");
        await httpClient.SendAsync(new()
        {
            Method = HttpMethod.Post,
            Content = JsonContent.Create(new {
                ConversationId = conversationId, Content = $"Hello from {id}" 
            }),
            RequestUri = new Uri(API_BASE_URL + "conversation/sendmessage")
        });
    }

    static async Task StartListener(int id, HttpListener? httpListener = null)
    {
        if (httpListener == null)
        { // Create a new listener if none passed through from previously running
            httpListener = new();
            httpListener.Prefixes.Add(TEST_BASE_URL + id + "/");
            httpListener.Start();
            Console.WriteLine($"User {id} listening for messages.");
        }

        HttpListenerContext context;
        do
        { // Keep refreshing http context until it exists
            context = httpListener.GetContext();
        } while (context == null);

        // Read message content and output
        using StreamReader reader = new(context.Request.InputStream);
        string response = reader.ReadToEnd();
        Console.WriteLine($"Response received by user id {id}:\n{response}\n");

        // Restart listening for updates
        await StartListener(id, httpListener);
    }
}
