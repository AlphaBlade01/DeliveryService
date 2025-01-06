
using System.Runtime.CompilerServices;

namespace DriverApp.Models;

public class Location
{
    public double Longitude { get; set; }
    public double Latitude { get; set; }

    public static implicit operator Location?(Microsoft.Maui.Devices.Sensors.Location? v)
    {
        return new() { Latitude = v.Latitude, Longitude = v.Longitude };
    }
}
