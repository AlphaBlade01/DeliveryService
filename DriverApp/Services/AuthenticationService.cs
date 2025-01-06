using DriverApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DriverApp.Services;

class Tokens
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

public class AuthenticationService
{
    private const string LOGIN_ENDPOINT = "authentication/login/";
    public const Role REQUIRED_ROLE = Role.Driver; // Role required to use this app
    private AppState appState;
    private JwtSecurityTokenHandler tokenHandler = new();

    public AuthenticationService(AppState appState)
    {
        this.appState = appState;
    }

    private async Task<Tokens?> SendAuthenticationRequest(HttpClient client, string email, string password)
    {
        string url = AppState.API_BASE_URL + LOGIN_ENDPOINT;
        // Send http request to authenticate using credentials
        HttpContent content = JsonContent.Create(new { Email = email, Password = password });
        HttpResponseMessage response = await client.PostAsync(url, content);

        // Read server response and return received tokens if successful response
        if (!response.IsSuccessStatusCode) return null;
        string rawContent = await response.Content.ReadAsStringAsync();
        Tokens? tokens = await response.Content.ReadFromJsonAsync<Tokens>();
        return tokens;
    }

    public async Task<User?> Authenticate(string email, string password)
    {
        // Hash password
        HttpClient client = new();
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));

        // Send http request to server and return null if no tokens received
        Tokens? tokens = await SendAuthenticationRequest(client, email, Convert.ToBase64String(hash));
        if (tokens == null) return null;

        // Parse access token and parse role claim from token as an Enum
        JwtSecurityToken token = tokenHandler.ReadJwtToken(tokens.AccessToken);
        var claims = token.Claims;
        Enum.TryParse(claims.First(c => c.Type == "role").Value, out Role role);

        // Create user from token and update authenticated user in AppState service
        User user = new()
        {
            Id = int.Parse(token.Claims.First(c => c.Type == "id").Value),
            Name = token.Claims.First(c => c.Type == "name").Value,
            Email = email,
            Role = role,
            HttpClient = client,
            TokenExpiration = token.ValidTo,
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken,
        };

        // Update authenticated user if they meet role requirement to use the app
        if (role == REQUIRED_ROLE)
        {
            appState.AuthenticatedUser = user;
            _ = appState.InitialiseOrders();
        }

        return user;
    }
}
