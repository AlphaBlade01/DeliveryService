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
        AuthenticationService authenticator;
        DeliveryServiceContext deliveryServiceContext;

        public AuthenticatorController(AuthenticationService authenticator, DeliveryServiceContext deliveryServiceContext) { 
            this.authenticator = authenticator;
            this.deliveryServiceContext = deliveryServiceContext;
        }

        [HttpGet("GetToken")]
        public async Task<IActionResult> GetToken(int? userId)
        {
            if (userId == null) return BadRequest(); // Ensure all parameters are specified

            User user = deliveryServiceContext.Users.First(x => x.Id == userId);
            Tokens? tokens = await authenticator.CreateToken(user);

            if (tokens != null) // Add cookie to Set-Cookie header under "jwt" key
                HttpContext.Response.Cookies.Append("jwt", tokens.AccessToken); 

            return Ok(); // Status code 200
        }

        [HttpPost("AuthorisationTest")]
        public IActionResult AuthorisationTest()
        {
            return Ok("Authorised"); // status code 200
        }
    }
}
