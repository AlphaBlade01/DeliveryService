using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Attributes;
using Server.Logic.Driver.Models;
using Server.Logic.Services;
using System.Text.RegularExpressions;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CustomerController : Controller
{
    private DeliveryServiceContext deliveryServiceContext;
    public DriverService driverService;

    public CustomerController(DeliveryServiceContext deliveryServiceContext, DriverService driverService)
    {
        this.deliveryServiceContext = deliveryServiceContext;
        this.driverService = driverService;
    }

    /// <summary>
    /// Gets customer's orders
    /// </summary>
    /// <param name="id">Customer's ID</param>
    /// <returns>List of orders</returns>
    [HttpGet]
    [RequiresRoles([Role.Manager, Role.Customer])]
    public IActionResult GetOrders(int? id)
    {
        string query = $"SELECT * FROM \"Orders\" WHERE \"CustomerId\" = {id}";
        IQueryable<Order> orders = deliveryServiceContext.Orders.FromSqlRaw(query);
        return Ok(orders);
    }

    /// <summary>
    /// Gets customer details from id
    /// </summary>
    /// <param name="id">Customer's id</param>
    /// <returns>Customer details</returns>
    [HttpGet]
    [RequiresRoles([Role.Manager, Role.Customer])]
    public IActionResult GetDetails(int id)
    {
        string query = $"SELECT * FROM \"Customers\" WHERE \"CustomerId\" = {id}";
        Customer? customer = deliveryServiceContext.Customers.FromSqlRaw(query).FirstOrDefault();
        return Ok(customer);
    }

    /// <summary>
    /// Creates a customer in the database
    /// </summary>
    /// <param name="userId">Customer's userId</param>
    /// <param name="address">Customer's address</param>
    [HttpPost]
    [RequiresRoles([Role.Manager])]
    public async Task<IActionResult> Create(int userId, string address)
    {
        string query = $"INSERT INTO \"Customers\" (\"UserId\", \"Address\") VALUES ({userId},'{address}')";
        bool success = await deliveryServiceContext.ExecuteSQL(query);
        return success ? Ok() : StatusCode(500);
    }

    /// <summary>
    /// Connects customer's webhook to driver tracking
    /// </summary>
    /// <param name="webhook">Webhook to connect</param>
    [RequiresRoles([Role.Customer])]
    [HttpPost]
    public IActionResult TrackLocation([FromBody] CustomerWebhook webhook)
    {
        // Ensure URL is in the correct format (either domain name or ip address)
        Regex urlPattern = new(@"https?:\/\/(([a-z]+\.){1,2}[a-z]+)|(([0-9]+\.){3}[0-9]+)(:\d*)?\/[^\s]*\/");
        if (!urlPattern.IsMatch(webhook.CallbackUrl))
            return BadRequest("Url must be in the form http://www.example.com/ or http://192.168.0.1/");

        // Connect customer to the driver service
        int customerId = AuthenticationService.GetUserIdFromContext(HttpContext);
        driverService.ConnectCustomer(customerId, webhook);
        return Ok();
    }

    /// <summary>
    /// Disconnects customer from driver tracking
    /// </summary>
    [RequiresRoles([Role.Customer])]
    [HttpPost]
    public IActionResult DisconnectTracking()
    {
        // Disconnect customer from driver service
        int customerId = AuthenticationService.GetUserIdFromContext(HttpContext);
        driverService.DisconnectCustomer(customerId);
        return Ok();
    }
}
