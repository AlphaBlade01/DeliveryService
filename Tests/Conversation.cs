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
    private const string API_BASE_URL = "http://localhost:5206/";
    private const string TEST_BASE_URL = "http://127.0.0.1:9000/";

    private static HttpClient httpClient = new();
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

        // Store access token for each user and connect them to server
        Dictionary<int, string> userTokens = [];
        foreach (int userId in logins.Keys)
        {
            string token = await FetchToken(userId);
            tasks.Add(Task.Run(async () => await StartListener(userId)));            
            await ConnectUser(userId, token);
            userTokens[userId] = token;
        }

        // Run tests in order
        foreach (var (userId, conversationId) in tests)
        {
            await SendMessage(userId, conversationId, userTokens[userId]);
        }

        await Task.WhenAll(tasks);
    }

    static async Task<string> FetchToken(int userId)
    {
        var res = await httpClient.PostAsync($"{API_BASE_URL}authentication/login/", 
            JsonContent.Create(logins[userId]));
        string cookie = res.Headers.First(h => h.Key == "Set-Cookie").Value.First();
        return cookie;
    }

    static async Task ConnectUser(int id, string token)
    {
        await httpClient.PostAsync(API_BASE_URL + "conversation/connect/", JsonContent.Create(new
        {
            CallbackUrl = TEST_BASE_URL + id + "/"
        }));
    }
    
    static async Task SendMessage(int id, int conversationId, string token)
    {
        await httpClient.SendAsync(new()
        {
            Method = HttpMethod.Post,
            Content = JsonContent.Create(new { ConversationId = conversationId, Content = "Hello" }),
            Headers = { { "Cookie", token } },
            RequestUri = new Uri(API_BASE_URL + "conversation/sendmessage")
        });
    }

    static async Task StartListener(int id, HttpListener? httpListener = null)
    {
        if (httpListener == null)
        {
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

        using StreamReader reader = new(context.Response.OutputStream);
        string response = reader.ReadToEnd();
        Console.WriteLine($"Response received by user id {id}:\n{response}\n");

        await StartListener(id, httpListener);
    }
}
