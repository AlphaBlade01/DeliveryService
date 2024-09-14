using Microsoft.EntityFrameworkCore;
using Server.Data.Models;

namespace Server.Data.Contexts;

public class DeliveryServiceContext : DbContext
{
    DbSet<Customer> Customers { get; set; }
    DbSet<Driver> Drivers { get; set; }
    DbSet<Manager> Managers { get; set; }
    DbSet<User> Users { get; set; }
    DbSet<Order> Orders { get; set; }
    DbSet<Product> Products { get; set; }

    public DeliveryServiceContext(DbContextOptions<DeliveryServiceContext> options) : base(options)
    { }
}
