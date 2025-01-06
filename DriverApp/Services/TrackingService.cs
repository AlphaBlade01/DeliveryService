using DriverApp.Models;
using System.Net.Http.Json;
using Location = DriverApp.Models.Location;

namespace DriverApp.Services;

public class TrackingService
{
    private const string UPDATE_ENDPOINT_URL = "driver/updatelocation";
    private AppState appState;

    public TrackingService(AppState appState)
    {
        this.appState = appState;
    }

    public async void SendUpdate(Location location)
    {
        // Fetch authenticated client & serialise location data
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpContent content = JsonContent.Create(location);
        // Send request to API endpoint
        await client.PostAsync(AppState.API_BASE_URL + UPDATE_ENDPOINT_URL, content);
    }
}
