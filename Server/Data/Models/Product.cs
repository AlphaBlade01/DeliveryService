using System.ComponentModel.DataAnnotations;

namespace Server.Data.Models;

public class Product
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    public string Description { get; set; }
    public float Price { get; set; }
}
