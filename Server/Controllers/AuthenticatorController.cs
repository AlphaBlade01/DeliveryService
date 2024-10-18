using Microsoft.AspNetCore.Mvc;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication;
using Server.Logic.Authentication.Models;
using Server.Logic.Authentication.Attributes;
using System.Diagnostics;

namespace Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticatorController : Controller
    {
        Authenticator authenticator;
        DeliveryServiceContext deliveryServiceContext;

        public AuthenticatorController(Authenticator authenticator, DeliveryServiceContext deliveryServiceContext) { 
            this.authenticator = authenticator;
            this.deliveryServiceContext = deliveryServiceContext;
        }

        [HttpGet("GetToken")]
        public async Task<IActionResult> Index(int? userId)
        {
            if (userId == null) return BadRequest(); // Ensure all parameters are specified

            User user = deliveryServiceContext.Users.First(x => x.Id == userId);
            Tokens? tokens = await authenticator.CreateToken(user);

            if (tokens != null)
                HttpContext.Response.Cookies.Append("jwt", tokens.AccessToken);

            return Ok();
        }

        [HttpPost("CustomerTest")]
        [RequiresRole(Role.Customer)]
        public IActionResult TestCustomer()
        {
            Debug.WriteLine("Customer let through");
            return Ok();
        }
    }
}
