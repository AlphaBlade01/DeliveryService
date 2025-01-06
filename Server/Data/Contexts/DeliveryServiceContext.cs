using Microsoft.EntityFrameworkCore;
using Server.Data.Models;

namespace Server.Data.Contexts;

public class DeliveryServiceContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Conversation> Conversations { get; set; }

    public DeliveryServiceContext() { }
    public DeliveryServiceContext(DbContextOptions<DeliveryServiceContext> options): base(options) { }

    /// <summary>
    /// Proxy for executing sql with error handling
    /// </summary>
    /// <param name="sql">SQL code to execute</param>
    /// <returns>Success</returns>
    public async Task<bool> ExecuteSQL(string sql)
    {
        try
        { // Try executing the sql
            await Database.ExecuteSqlRawAsync(sql);
            return true;
        }
        catch (Exception ex)
        { // Write exception to console if thrown
            Console.WriteLine(ex.ToString());
            return false;
        }
    }
}
