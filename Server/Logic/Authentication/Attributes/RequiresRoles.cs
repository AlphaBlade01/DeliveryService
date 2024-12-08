using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Server.Data.Models;
using Server.Logic.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Server.Logic.Authentication.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class RequiresRoles : Attribute, IAuthorizationFilter
{
    private JwtSecurityTokenHandler tokenHandler = new();
    private readonly Role[] requiredRoles;

    public RequiresRoles(Role[] requiredRoles)
    {
        this.requiredRoles = requiredRoles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string accessKey = AuthenticationService.ACCESS_TOKEN_KEY;
        StringValues cookies = context.HttpContext.Request.Headers.Cookie; // Get cookie headers
        string? cookie = cookies.FirstOrDefault();
        Regex regex = new("access=([^;]+)");

        if (cookie == null || !regex.IsMatch(cookie)) // If no cookie is set
        {
            context.Result = new UnauthorizedObjectResult("Unauthenticated"); // Responds with 401
            return;
        }

        string? rawJwt = regex.Match(cookie).Groups[1].Value; // Fetch jwt cookie
        JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(rawJwt);
        Claim? roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "role");
        
        if (!requiredRoles.ToList().Exists(r => r.ToString() == roleClaim?.Value)) // If role isn't in required roles
        {
            context.Result = new UnauthorizedResult(); // Responds with unauthorised 401
            return;
        }
    }
}
