using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Attributes;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class MarketController : Controller
{
    private const int PAGE_SIZE = 10;
    private DeliveryServiceContext deliveryServiceContext;
    private readonly string productImagesPath;


    public MarketController(IWebHostEnvironment hostingEnvironment, DeliveryServiceContext deliveryServiceContext)
    {
        this.deliveryServiceContext = deliveryServiceContext;
        productImagesPath = $"{hostingEnvironment.ContentRootPath}/Data/UploadedFiles/ProductImages/";
    }

    /// <summary>
    /// Gets products on specified page
    /// </summary>
    /// <param name="page">Which page (10 entries) of the database to query</param>
    /// <returns>List of products</returns>
    [HttpGet]
    public IActionResult GetProducts(int page)
    {
        string query = $"SELECT * FROM \"Products\" WHERE \"Id\" >= {(page - 1) * PAGE_SIZE} AND \"Id\" < {page * PAGE_SIZE}";
        IQueryable<Product> products = deliveryServiceContext.Database.SqlQueryRaw<Product>(query);
        return Ok(products);
    }

    /// <summary>
    /// Get image of specified product
    /// </summary>
    /// <param name="id">id of product</param>
    /// <returns>PNG image</returns>
    [HttpGet]
    public IActionResult GetProductImage(int id)
    {
        string filePath = productImagesPath + id;
        byte[] imageBytes = System.IO.File.ReadAllBytes(filePath);
        return File(imageBytes, "image/png");
    }

    /// <summary>
    /// Gets all orders in the database
    /// </summary>
    /// <returns>List of orders</returns>
    [HttpGet]
    [RequiresRoles([Role.Manager])]
    public IActionResult GetAllOrders()
    {
        // Query database and return results
        string query = "SELECT * FROM \"Orders\"";
        IQueryable<Order> orders = deliveryServiceContext.Orders.FromSqlRaw(query);
        return Ok(orders);
    }


    /// <summary>
    /// Returns details about an order
    /// </summary>
    /// <param name="id">Order to fetch details for</param>
    /// <returns>Order with specified ID</returns>
    [HttpGet]
    [RequiresRoles([Role.Manager])]
    public IActionResult GetOrderDetails(int id)
    {
        // Query database for order, including data from:
        // Order's customer, driver and their users
        string query = $"SELECT * FROM \"Orders\" WHERE \"Id\" = {id}";
        Order? order = deliveryServiceContext.Orders.FromSqlRaw(query)
            .Include(o => o.Customer).Include(o => o.Customer.User)
            .Include(o => o.Driver).Include(o => o.Driver.User)
            .Include(o => o.Product)
            .FirstOrDefault();
        return Ok(order);
    }


    /// <summary>
    /// Updates specified order with new status
    /// </summary>
    /// <param name="orderId">order to update</param>
    /// <param name="newStatus">status to change to</param>
    [HttpPost]
    [RequiresRoles([Role.Manager, Role.Driver])]
    public IActionResult UpdateStatus(int orderId, int status)
    {
        string query = $"UPDATE \"Orders\" SET \"Status\" = {status} WHERE \"Id\" = {orderId}";
        deliveryServiceContext.Database.ExecuteSqlRaw(query);
        return Ok();
    }
}
