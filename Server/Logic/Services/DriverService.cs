using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Server.Logic.Authentication.Models;
using Server.Logic.Driver.Models;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;

namespace Server.Logic.Services
{
    public class DriverService
    {
        private HttpClient httpClient = new();
        private Dictionary<int, CustomerWebhook> connectedCustomers = [];
        private Dictionary<int, Location> connectedDrivers = [];

        public DriverService() { }

        public void ConnectCustomer(int customerId, CustomerWebhook customerWebhook)
        {
            connectedCustomers.Add(customerId, customerWebhook);
        }

        public void DisconnectCustomer(int customerId)
        {
            connectedCustomers.Remove(customerId);
        }

        public void SendDriverLocation(int driverId)
        {
            if (!connectedDrivers.TryGetValue(driverId, out Location? location)) return;

            foreach (CustomerWebhook webhook in connectedCustomers.Values.Where(c => c.DriverId == driverId))
            {
                string content = JsonSerializer.Serialize(location);
                httpClient.PostAsync(webhook.CallbackUrl, new StringContent(content));
            }
        }

        public void UpdateLocation(int driverId, Location location)
        {
            connectedDrivers[driverId] = location;
        }
    }
}
