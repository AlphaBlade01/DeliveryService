using DriverApp.Models;
using PolylineEncoder.Net.Utility.Decoders;
using System.Net.Http.Json;
using System.Text.Json;
using Location = DriverApp.Models.Location;

namespace DriverApp.Services;

class GetCoordsResponse
{
    public string lat { get; set; }
    public string lon { get; set; }
}

public class Instruction
{
    public string Text { get; set; }
    public int Time { get; set; }
}

class EncodedPath
{
    public string Points { get; set; }
    public List<Instruction> Instructions { get; set; }
}

class GetRouteResponse
{
    public List<EncodedPath> Paths { get; set; }
}

public class Path
{
    public List<Location> Points { get; set; }
    public List<Instruction> Instructions { get; set; }
}

public class LocationService
{
    private const string GET_COORDS_URL = "https://nominatim.openstreetmap.org/search?format=json&addressdetails=1";
    private const string GET_ROUTE_URL = "http://192.168.0.100:8989/route";
    private AppState appState;

    public LocationService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task<Location> GetCoords(string query)
    {
        // Send HTTP request to API to get coordinates from address
        string url = $"{GET_COORDS_URL}&q={query}";
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpResponseMessage response = await client.GetAsync(url);

        // Parse JSON response into objects of GetCoordsResponse class
        var coords_list = await response.Content.ReadFromJsonAsync<List<GetCoordsResponse>>();
        GetCoordsResponse? coords = coords_list?.First();

        // Create a location object, assigning response properties to their respective counterparts
        return new() { Latitude = double.Parse(coords.lat), Longitude = double.Parse(coords.lon) };
    }

    public async Task<Path> GetRoute(Location from, Location to)
    {
        // Send Http request to endpoint to fetch route between two coordinates
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpContent payload = JsonContent.Create(new
        {
            profile = "car", // The delivery van will be able to use the same route as a car
            points = new double[][] {
                [from.Longitude, from.Latitude],
                [to.Longitude, to.Latitude]
            }
        });

        // Read and parse response into object of response model class
        HttpResponseMessage response = await client.PostAsync(GET_ROUTE_URL, payload);
        JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
        GetRouteResponse? route = await response.Content.ReadFromJsonAsync<GetRouteResponse>(options);
        if (route == null) return null;

        // Decode points into a list of coordinates represented by a Location object, then return
        Decoder decoder = new();
        var decodedPoints = decoder.Decode(route.Paths.First().Points);
        var decodedPath = new Path()
        {
            Instructions = route.Paths.First().Instructions, // Keep instructions property the same
            Points = decodedPoints // Convert each decoded point into Location object
                        .Select(p => new Location() { Latitude = p.Latitude, Longitude = p.Longitude })
                        .ToList()
        };
        return decodedPath;
    }
}
