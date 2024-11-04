using Microsoft.AspNetCore.Mvc;
using Server.Data.Contexts;
using Server.Logic.Driver.Models;
using Server.Logic.Services;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class DriverController : Controller
{
    DriverService driverService;
    DeliveryServiceContext deliveryServiceContext;

    public DriverController(DriverService driverService, DeliveryServiceContext deliveryServiceContext)
    {
        this.driverService = driverService;
        this.deliveryServiceContext = deliveryServiceContext;
    }

    [HttpPost]
    public IActionResult UpdateLocation(int driverId, [FromBody] Location location)
    {
        driverService.SetLocation(driverId, location);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> AssignOrder(int driverId, int orderId)
    {
        return Ok();
    }
}
