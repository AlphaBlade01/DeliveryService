using Server.Logic.Driver.Models;

namespace Server.Logic.Services;

public class DriverService
{
    private Dictionary<int, Location> activeDrivers = [];

    public DriverService() { }

    public void RemoveDriver(int id)
    {
        activeDrivers.Remove(id);
    }

    public void SetLocation(int id, Location location)
    {
        activeDrivers[id] = location;
    }
}
