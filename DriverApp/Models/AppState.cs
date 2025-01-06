
using System.Net.Http.Json;
using System.Text.Json;

namespace DriverApp.Models;

public class AppState
{
    public const string API_BASE_URL = "http://192.168.0.100:5206/";
    public User AuthenticatedUser { get; set; }
    public List<Order> Orders { get; set; }

    public async Task InitialiseOrders()
    {
        string url = API_BASE_URL + "driver/getassignedorders/";
        var response = await AuthenticatedUser.HttpClient.GetAsync(url);
        var orders = await response.Content.ReadFromJsonAsync<List<Order>>();
        Orders = orders;
    }
}
