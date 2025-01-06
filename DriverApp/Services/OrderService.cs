using DriverApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverApp.Services;

public class OrderService
{
    private const string CHANGE_STATUS_URL = "market/updatestatus";
    private AppState appState;

    public OrderService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task ChangeStatus(int orderId, OrderStatus status)
    {
        // Send HTTP request to endpoint with correct parameters
        string url = $"{AppState.API_BASE_URL}{CHANGE_STATUS_URL}?orderId={orderId}&status={(int)status}";
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        await client.PostAsync(url, null);
    }
}
