using System.Net;
using System.Net.Http.Json;

namespace Tests;

public class CustomerDriverTracking
{
    const string API_BASE_URL = "http://localhost:7119/";
    const string BASE_URL = "http://localhost:7200/";
    HttpClient client = new();
    Dictionary<int, int> customerDrivers = new()
    { // Driver each customer is listening to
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
        { // If no previous listener passed through, create one
            listener = new();
            listener.Prefixes.Add(BASE_URL + id);
            listener.Start();
        }

        while (await listener.GetContextAsync() == null)
        { // Yield execution until a response is received
            continue;
        }

        // Output customer id and restart listening
        Console.WriteLine($"[{DateTime.Now}]: Customer id {id} received update");
        StartCustomerListener(id, listener);
    }

    private async void ConnectCustomer(int id)
    {
        // Send tracking request for customer 
        Dictionary<string, object> payload = new()
        {
            { "callbackUrl", BASE_URL + id },
            { "driverId", customerDrivers[id] }
        };
        await client.PostAsync(API_BASE_URL + "customer/tracklocation", JsonContent.Create(payload));
    }
}