using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }
    public int UserId { get; set; }
    public string Address { get; set; }

    public User User { get; set; }
}
