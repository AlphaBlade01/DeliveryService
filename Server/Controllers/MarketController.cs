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
}
