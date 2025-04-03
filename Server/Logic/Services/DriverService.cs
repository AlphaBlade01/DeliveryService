using Server.Logic.Driver.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace Server.Logic.Services;

public class DriverService
{
    private HttpClient httpClient = new();
    private ConcurrentDictionary<int, CustomerWebhook> connectedCustomers = [];
    private ConcurrentDictionary<int, Location> connectedDrivers = [];

    public DriverService() { }

    /// <summary>
    /// Connects a customer's webhook to the service
    /// </summary>
    /// <param name="customerId">Customer's ID</param>
    /// <param name="customerWebhook">Customer's webhook</param>
    public void ConnectCustomer(int customerId, CustomerWebhook customerWebhook)
    {
        connectedCustomers[customerId] = customerWebhook;

        // Send current location record if found
        bool found = connectedDrivers.TryGetValue(customerWebhook.DriverId, out Location? location);
        if (found) SendLocation(customerWebhook, location);
        if (found) Console.WriteLine($"Sending {location.Latitude} {location.Longitude}");
    }

    /// <summary>
    /// Disconnects customer's webhook from service
    /// </summary>
    /// <param name="customerId">Customer's ID</param>
    public void DisconnectCustomer(int customerId)
    {
        connectedCustomers.Remove(customerId, out _);
    }

    /// <summary>
    /// Sends driver's location to all of their connected customers
    /// </summary>
    /// <param name="driverId">Driver's ID</param>
    public void SendDriverLocation(int driverId)
    {
        // Make sure driver is connected
        if (!connectedDrivers.TryGetValue(driverId, out Location? location)) return;

        // Send all of the driver's listeners the update
        foreach (CustomerWebhook webhook in connectedCustomers.Values.Where(c => c != null && c.DriverId == driverId))
        {
            SendLocation(webhook, location);
        }
    }

    /// <summary>
    /// Updates driver's location and sends it out to customers
    /// </summary>
    /// <param name="driverId">Driver's ID</param>
    /// <param name="location">Updated location</param>
    public void UpdateLocation(int driverId, Location location)
    {
        connectedDrivers[driverId] = location;
        SendDriverLocation(driverId);
    }

    /// <summary>
    /// Removes driver's location record 
    /// </summary>
    /// <param name="driverId">Driver's ID</param>
    public void DisconnectDriver(int driverId)
    {
        connectedDrivers.Remove(driverId, out _);
        // Notify driver's connected customers about disconnect by sending null to each customer
        foreach (CustomerWebhook webhook in connectedCustomers.Values.Where(c => c.DriverId == driverId))
        {
            httpClient.PostAsync(webhook.CallbackUrl, null);
        }
    }

    /// <summary>
    /// Sends location to specified webhook
    /// </summary>
    /// <param name="webhook">Webhook to send to</param>
    /// <param name="location">Location to send</param>
    private void SendLocation(CustomerWebhook webhook, Location location)
    {
        string content = JsonSerializer.Serialize(location);
        try
        {
            Console.WriteLine("Sending to customer.");
            httpClient.PostAsync(webhook.CallbackUrl, new StringContent(content));
        } catch (Exception e)
        {
            Console.WriteLine(e.ToString());
        }
    }
}
