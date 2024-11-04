using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class MarketController : Controller
{
    private const int PAGE_SIZE = 10;
    private DeliveryServiceContext deliveryServiceContext;


    public MarketController(DeliveryServiceContext deliveryServiceContext)
    {
        this.deliveryServiceContext = deliveryServiceContext;
    }

    [HttpGet]
    public IActionResult GetProducts(int page)
    {
        FormattableString query = $"SELECT * FROM \"Products\" WHERE \"Id\" >= {(page - 1) * PAGE_SIZE} AND \"Id\" < {page * PAGE_SIZE};";
        IQueryable<Product> products = deliveryServiceContext.Database.SqlQuery<Product>(query);
        return Ok(products);
    }
}
