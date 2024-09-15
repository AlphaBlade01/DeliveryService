using Microsoft.AspNetCore.Mvc;
using Server.Data.Contexts;
using Server.Data.Models;

namespace Server.Controllers;

[ApiController]
[Route("[controller]")]
public class DbTestController : Controller
{
    private IServiceProvider _services;
    private DeliveryServiceContext _deliveryContext;

    public DbTestController(IServiceProvider services)
    {
        _services = services;
        _deliveryContext = services.GetRequiredService<DeliveryServiceContext>();
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(string name, string email)
    {
        User user = new() { Name = name, Email = email, PasswordHash = "TestPasswordHash", RefreshToken = "VerySecureToken" };
        await _deliveryContext.Users.AddAsync(user);
        await _deliveryContext.SaveChangesAsync();

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(string name, string description, float price)
    {
        Product product = new() { Name = name, Description = description, Price = price };
        await _deliveryContext.Products.AddAsync(product);
        await _deliveryContext.SaveChangesAsync();

        return Ok();
    }
}
