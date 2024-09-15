using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

public class Driver
{
    [Key]
    public int DriverId { get; set; }
    public int UserId { get; set; }
    [MaxLength(10)]
    public string VehicleReg {  get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; }
}
