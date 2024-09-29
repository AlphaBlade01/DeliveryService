using System.ComponentModel.DataAnnotations;

namespace Server.Data.Models;

public enum Role
{
    Customer,
    Driver,
    Manager
}

public class User
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    [MaxLength(254)]
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string RefreshToken { get; set; }
    public DateTime TokenExpiration { get; set; }
    public Role Role { get; set; }
}
