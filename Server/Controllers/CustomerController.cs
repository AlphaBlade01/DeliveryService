using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CustomerController : Controller
{
    private DeliveryServiceContext deliveryServiceContext;

    public CustomerController(DeliveryServiceContext deliveryServiceContext)
    {
        this.deliveryServiceContext = deliveryServiceContext;
    }

    /// <summary>
    /// Gets customer's orders
    /// </summary>
    /// <param name="id">Customer's ID</param>
    /// <returns>List of orders</returns>
    [HttpGet]
    public IActionResult GetOrders(int id)
    {
        string query = $"SELECT * FROM \"Orders\" WHERE CustomerId = {id}";
        IQueryable<Order> orders = deliveryServiceContext.Database.SqlQueryRaw<Order>(query);
        return Ok(orders);
    }

    /// <summary>
    /// Gets customer details from id
    /// </summary>
    /// <param name="id">Customer's id</param>
    /// <returns>Customer details</returns>
    [HttpGet]
    public IActionResult GetDetails(int id)
    {
        string query = $"SELECT * FROM \"Customers\" WHERE Id = {id}";
        Customer customer = deliveryServiceContext.Database.SqlQueryRaw<Customer>(query).First();
        return Ok(customer);
    }

    /// <summary>
    /// Creates a customer in the database
    /// </summary>
    /// <param name="userId">Customer's userId</param>
    /// <param name="address">Customer's address</param>
    [HttpPost]
    public async Task<IActionResult> Create(int userId, string address)
    {
        string query = $"INSERT INTO \"Customers\" (\"UserId\", \"Address\") VALUES ({userId},{address})";
        bool success = await deliveryServiceContext.ExecuteSQL(query);
        return success ? Ok() : StatusCode(500);
    }
}
