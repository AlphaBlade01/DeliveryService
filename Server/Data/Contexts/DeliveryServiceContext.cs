using Microsoft.EntityFrameworkCore;
using Server.Data.Models;

namespace Server.Data.Contexts;

public class DeliveryServiceContext(DbContextOptions<DeliveryServiceContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
}
