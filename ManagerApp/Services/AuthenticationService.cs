using ManagerApp.Models;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace ManagerApp.Services;

class Tokens
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

public class AuthenticationService
{
    private const string LOGIN_ENDPOINT = "authentication/login/";
    private AppState appState;

    public AuthenticationService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task<User?> Authenticate(string email, string password)
    {
        // Hash password
        SHA256 sha256 = SHA256.Create();
        byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

        // Send http request to authenticate using credentials
        HttpClient client = new();
        HttpResponseMessage response = await client.SendAsync(new()
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri(AppState.API_BASE_URL),
            Content = JsonContent.Create(new
            {
                Email = email,
                Password = password
            })
        });

        // Set current authenticated user as returned user if successful response
        if (!response.IsSuccessStatusCode) return null;
        Tokens? tokens = await response.Content.ReadFromJsonAsync<Tokens>();
        if (tokens == null) return null;

        

        User user = new()
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken,
        };
    }
}
