using System.Net;
using System.Net.Http.Json;

namespace Tests;

public class CustomerDriverTracking
{
    const string API_BASE_URL = "http://localhost:7119/";
    const string BASE_URL = "http://localhost:7200/";
    HttpClient client = new();
    Dictionary<int, int> customerDrivers = new()
    {
        { 1, 1 },
        { 2, 1 },
        { 3, 2 },
        { 4, 2 }
    };

    [Fact]
    public void ConnectCustomers()
    {
        // Start webhook server for each customer
        foreach (KeyValuePair<int, int> entry in customerDrivers)
        {
            StartCustomerListener(entry.Key);
            ConnectCustomer(entry.Key);
        }
    }

    private async void StartCustomerListener(int id, HttpListener? listener = null)
    {
        if (listener == null)
        {
            listener = new();
            listener.Prefixes.Add(BASE_URL + id);
            listener.Start();
        }

        while (await listener.GetContextAsync() == null)
        {
            continue;
        }

        Console.WriteLine($"[{DateTime.Now}]: Customer id {id} received update");
        StartCustomerListener(id, listener);
    }

    private async void ConnectCustomer(int id)
    {
        Dictionary<string, object> payload = new()
        {
            { "callbackUrl", BASE_URL + id },
            { "driverId", customerDrivers[id] }
        };
        await client.PostAsync(API_BASE_URL + "customer/tracklocation", JsonContent.Create(payload));
    }
}