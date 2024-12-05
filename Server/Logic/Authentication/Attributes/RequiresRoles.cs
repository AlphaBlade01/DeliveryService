using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using Server.Data.Contexts;
using Server.Data.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Server.Logic.Authentication.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class RequiresRoles : Attribute, IAuthorizationFilter
{
    private const string ACCESS_TOKEN_KEY = "access";

    private JwtSecurityTokenHandler tokenHandler = new();
    private readonly Role[] requiredRoles;

    public RequiresRoles(Role[] requiredRoles)
    {
        this.requiredRoles = requiredRoles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        StringValues cookies = context.HttpContext.Request.Headers.Cookie; // Get cookie headers
        string? rawJwt = cookies.FirstOrDefault(c => c.StartsWith(ACCESS_TOKEN_KEY))?.Remove(0, ACCESS_TOKEN_KEY.Length + 1); // Fetch jwt cookie

        if (rawJwt == null) // If no cookie is set
        {
            context.Result = new UnauthorizedObjectResult("Unauthenticated"); // Responds with 401
            return;
        }

        JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(rawJwt);
        Claim? roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "role");
        
        if (!requiredRoles.ToList().Exists(r => r.ToString() == roleClaim?.Value)) // If role isn't in required roles
        {
            context.Result = new UnauthorizedResult(); // Responds with unauthorised 401
            return;
        }
    }
}
