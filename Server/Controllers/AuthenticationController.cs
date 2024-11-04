using Microsoft.AspNetCore.Mvc;
using Server.Data.Models;
using Server.Logic.Authentication;
using Server.Logic.Authentication.Models;
using Server.Logic.Authentication.Attributes;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AuthenticationController : Controller
{
    AuthenticationService authenticationService;

    public AuthenticationController(AuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;
    }

    /// <summary>
    /// Generate access token from provided user credentials
    /// </summary>
    /// <param name="credentials">Credentials for logging in</param>
    /// <returns>Access token</returns>
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] UserCredentials credentials)
    {
        User? validUser = await authenticationService.VerifyCredentials(credentials);
        if (validUser == null) return Forbid(); // 403 Forbidden if credentials aren't valid

        Tokens tokens = await authenticationService.CreateToken(validUser);
        Response.Cookies.Append("access", tokens.AccessToken);

        return Ok();
    }
}
