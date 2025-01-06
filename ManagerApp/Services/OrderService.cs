using ManagerApp.Models;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace ManagerApp.Services;

public class OrderService
{
    private const string GET_ORDERS_URL = "market/getallorders/";
    private const string GET_DETAILS_URL = "market/getorderdetails";
    private const string UPDATE_STATUS_URL = "market/updatestatus";
    private AppState appState;

    public OrderService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task<List<Order>> GetAllOrders()
    {
        // Send authenticated request to get all orders from server
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpResponseMessage response = await client.GetAsync(AppState.API_BASE_URL + GET_ORDERS_URL);
        List<Order>? orders = await response.Content.ReadFromJsonAsync<List<Order>>();
        return orders ?? [];
    }

    public async Task<Order?> GetOrderDetails(int id)
    {
        // Fetch order by ID from server
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        string url = $"{AppState.API_BASE_URL}{GET_DETAILS_URL}?id={id}";
        HttpResponseMessage response = await client.GetAsync(url);

        // Parse response into order model & return
        Order? order = await response.Content.ReadFromJsonAsync<Order>();
        return order;
    }

    public async Task UpdateStatus(int orderId, OrderStatus status)
    {
        // Constructing endpoint URL with correct parameters 
        string url = $"{AppState.API_BASE_URL}{UPDATE_STATUS_URL}?orderId={orderId}&status={(int)status}";
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        // Sending HTTP post request to endpoint
        await client.PostAsync(url, null);
    }
}
