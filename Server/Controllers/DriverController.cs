using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Attributes;
using Server.Logic.Driver.Models;
using Server.Logic.Services;
using System.Security.Claims;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class DriverController : Controller
{
    DeliveryServiceContext deliveryServiceContext;
    DriverService driverService;

    public DriverController(DeliveryServiceContext deliveryServiceContext,
        DriverService driverService,
        AuthenticationService authenticationService)
    {
        this.deliveryServiceContext = deliveryServiceContext;
        this.driverService = driverService;
    }

    /// <summary>
    /// Assigns a driver to the specified order
    /// </summary>
    /// <param name="driverId">Driver to be assigned to the order</param>
    /// <param name="orderId">Order to be assigned the driver</param>
    [HttpPost]
    [RequiresRoles([Role.Manager])]
    public async Task<IActionResult> AssignOrder(int driverId, int orderId)
    {
        string query = $"UPDATE \"Orders\" SET \"DriverId\" = {driverId} WHERE \"Id\" = {orderId}";
        bool success = await deliveryServiceContext.ExecuteSQL(query);
        return success ? Ok() : NotFound();
    }

    /// <summary>
    /// Gets details of specified driver
    /// </summary>
    /// <param name="driverId">ID of driver to fetch</param>
    /// <returns>Driver details</returns>
    [HttpGet]
    public IActionResult GetDriverDetails(int driverId)
    {
        string query = $"SELECT * FROM \"Drivers\" WHERE Id = ${driverId}";
        Driver driver = deliveryServiceContext.Database.SqlQueryRaw<Driver>(query).First();
        return Ok(driver);
    }

    /// <summary>
    /// Creates driver with specified info
    /// </summary>
    /// <param name="userId">userid of driver</param>
    /// <param name="vehicleReg">vehicle reg of driver</param>
    [HttpPost]
    [RequiresRoles([Role.Manager])]
    public async Task<IActionResult> CreateDriver(int userId, int vehicleReg)
    {
        string query = $"INSERT INTO \"Drivers\" (\"UserId\", \"VehicleReg\") VALUES ({userId},{vehicleReg})";
        bool success = await deliveryServiceContext.ExecuteSQL(query);
        return success ? Ok() : StatusCode(500);
    }

    /// <summary>
    /// Gets orders assigned for driver
    /// </summary>
    /// <param name="driverId">id of driver</param>
    /// <returns>list of orders</returns>
    [HttpGet]
    public IActionResult GetAssignedOrders()
    {
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        int driverId = deliveryServiceContext.Drivers.Where(d => d.UserId == userId).First().DriverId;
        string query = $"SELECT * FROM \"Orders\" WHERE \"DriverId\" = {driverId}";
        IQueryable<Order> orders = deliveryServiceContext.Orders.FromSqlRaw(query)
            .Include(o => o.Product)
            .Include(o => o.Customer)
            .Include(o => o.Customer.User)
            .OrderBy(o => o.Id);
        return Ok(orders);
    }

    /// <summary>
    /// Updates the server's records of the driver's location
    /// </summary>
    /// <param name="location">Updated location</param>
    [HttpPost]
    [RequiresRoles([Role.Driver])]
    public IActionResult UpdateLocation([FromBody] Location location)
    {
        // If latitude or longitude is out of bounds then error
        if (Math.Abs(location.Latitude) > 90 || Math.Abs(location.Longitude) > 180)
            return BadRequest();
        Console.WriteLine($"Update: {location.Latitude}, {location.Longitude}");
        // Forward location to driver service, fetching driverId from db using userId
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        string query = $"SELECT * FROM \"Drivers\" WHERE \"UserId\" = {userId}";
        int driverId = deliveryServiceContext.Drivers.FromSqlRaw(query).First().DriverId;
        driverService.UpdateLocation(driverId, location);

        return Ok();
    }

    /// <summary>
    /// Disconnects driver from driver service
    /// </summary>
    [HttpPost]
    [RequiresRoles([Role.Driver])]
    public IActionResult Disconnect()
    {
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        driverService.DisconnectDriver(userId);
        return Ok();
    }
}
