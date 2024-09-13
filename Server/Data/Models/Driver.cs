using System.ComponentModel.DataAnnotations;

namespace Server.Data.Models;

public class Driver
{
    [Key]
    public int DriverId { get; set; }
    public int UserId { get; set; }
    public string VehicleReg {  get; set; }

    public User User { get; set; }
}
