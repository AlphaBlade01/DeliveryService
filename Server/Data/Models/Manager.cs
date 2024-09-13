using System.ComponentModel.DataAnnotations;

namespace Server.Data.Models;

public class Manager
{
    [Key]
    public int ManagerId { get; set; }
    public int UserId { get; set; }

    public User User { get; set; }
}
