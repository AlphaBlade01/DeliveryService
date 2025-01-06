using ManagerApp.Models;

namespace ManagerApp.Services;

public class DriverService
{
    private const string ASSIGN_ORDER_URL = "driver/assignorder/";
    private AppState appState;

    public DriverService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task AssignOrder(int orderId, int driverId)
    {
        // Construct URL with correct parameters & send post request to correct endpoint
        string url = $"{AppState.API_BASE_URL}{ASSIGN_ORDER_URL}?driverId={driverId}&orderId={orderId}";
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        await client.PostAsync(url, null);
    }
}
