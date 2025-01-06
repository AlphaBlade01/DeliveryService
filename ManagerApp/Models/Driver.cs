namespace ManagerApp.Models;

public class Driver
{
    public int DriverId { get; set; }
    public int UserId { get; set; }
    public string VehicleReg { get; set; }
    public User User { get; set; }
}
