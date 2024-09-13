using Microsoft.EntityFrameworkCore;
using Server.Data.Models;

namespace Server.Data.Contexts;

public class DeliveryServiceContext : DbContext
{
    DbSet<Customer> Customers { get; set; }
    DbSet<Driver> Drivers { get; set; }
    DbSet<Manager> Managers { get; set; }
    DbSet<User> Users { get; set; }

    private IConfiguration configuration;

    public DeliveryServiceContext(IConfiguration _configuration)
    {
        configuration = _configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("Database"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}
