namespace DriverApp.Models;

public class AppState
{
    public const string API_BASE_URL = "http://192.168.0.100:5206/";
    public User? AuthenticatedUser { get; set; }
}
