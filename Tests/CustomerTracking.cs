using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Tests;

class Login
{
    public required string email { get; set; }
    public required string password { get; set; }
}

public class CustomerTracking
{
    const string API_BASE_URL = "http://localhost:5206/";
    const string BASE_URL = "http://127.0.0.1:7200/";
    static HttpClient client = new();
    static Dictionary<int, int> customerDrivers = new()
    {
        { 1, 1 },
        { 2, 1 },
        { 3, 2 },
        { 4, 2 }
    };
    static Dictionary<int, Login> customerLogins = new()
    {
        {1, new Login() { email = "jane@doe.com", password = "uvwxyz" } },
        {2, new Login() { email = "rexford@example.com", password = "pqrst" } },
        {3, new Login() { email = "thelma.s@gmail.com", password = "w23idk" } },
        {4, new Login() { email = "pat.olmo@yahoo.com", password = "47wels" } }
    };

    public async static Task Main()
    {
        await ConnectCustomers();
    }

    public static async Task ConnectCustomers()
    {
        List<Task> tasks = [];

        // Start webhook server for each customer
        foreach (KeyValuePair<int, int> entry in customerDrivers)
        {
            string cookie = await AuthenticateCustomer(customerLogins[entry.Key]);
            tasks.Add(StartCustomerListener(entry.Key));
            _ = ConnectCustomer(entry.Key, cookie);
        }

        await Task.WhenAll(tasks);
    }

    private static async Task<string> AuthenticateCustomer(Login login)
    {
        HttpResponseMessage res = await client.PostAsync($"{API_BASE_URL}authentication/login/", JsonContent.Create(login));
        string cookie = res.Headers.First(h => h.Key == "Set-Cookie").Value.First();
        return cookie;
    }

    private static async Task StartCustomerListener(int id, HttpListener? listener = null)
    {
        if (listener == null)
        {
            listener = new();
            listener.Prefixes.Add(BASE_URL + id + '/');
            listener.Start();
            Console.WriteLine($"Started listener for id {id}");
        }

        while (await listener.GetContextAsync() == null)
        {
            continue;
        }

        Console.WriteLine($"[{DateTime.Now}]: Customer id {id} received update");
        _ = StartCustomerListener(id, listener);
    }

    private static async Task ConnectCustomer(int id, string cookie)
    {
        Dictionary<string, object> payload = new()
        {
            { "callbackUrl", BASE_URL + id + '/' },
            { "driverId", customerDrivers[id] }
        };
        HttpRequestMessage req = new()
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri(API_BASE_URL + "customer/tracklocation/"),
            Headers = { { "Cookie", cookie } },
            Content = JsonContent.Create(payload)
        };
        await client.SendAsync(req);
    }
}