#if ANDROID
using Android.App;
using Android.Net.Wifi;
#endif
using CustomerApp.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Location = CustomerApp.Models.Location;

namespace CustomerApp.Services;

public class TrackingService
{
    private const string TRACKING_ENDPOINT_URL = "customer/tracklocation";
    private const string STOP_ENDPOINT_URL = "customer/disconnecttracking";
    private const int LISTENER_PORT = 64420;
    private string webhookUrl = $"http://127.0.0.1:{LISTENER_PORT}/";
    private AppState appState;
    private HttpListener listener;
    public delegate void UpdateReceivedEventHandler(object sender, Location location);
    public event UpdateReceivedEventHandler UpdateReceived;

    public TrackingService(AppState appState)
    {
        this.appState = appState;
        // Create new listener on resolved webhook URL
        listener = new();
        listener.Prefixes.Add($"http://+:{LISTENER_PORT}/");
    }

    private async Task StartListener()
    {
        // Start webhook listener & wait for response
        listener.Start();
        HttpListenerContext context = await listener.GetContextAsync();
        _ = StartListener();

        // Read response from server
        using var contentReader = new StreamReader(context.Request.InputStream);
        string rawResponse = contentReader.ReadToEnd();
        Location? updatedLocation = JsonSerializer.Deserialize<Location>(rawResponse);

        // Invoke event if location received
        if (updatedLocation == null) return;
        UpdateReceived.Invoke(this, updatedLocation);
    }

    public async Task ConnectTracking(int driverId)
    {
        // Fetch authenticated client & send connect request to server
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpContent content = JsonContent.Create(new
        { // Request payload containing webhook URL and driver id to listen to
            CallbackUrl = webhookUrl,
            DriverId = driverId,
        });
        // Start listener & send http request
        _ = Task.Run(StartListener);
        await client.PostAsync(AppState.API_BASE_URL + TRACKING_ENDPOINT_URL, content);
    }

    public async Task StopTracking()
    {
        listener.Stop();
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        await client.PostAsync(AppState.API_BASE_URL + STOP_ENDPOINT_URL, null);
    }
}
