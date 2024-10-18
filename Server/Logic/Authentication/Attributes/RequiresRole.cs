using Microsoft.AspNetCore.Authorization;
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
public class RequiresRole : Attribute, IAuthorizationFilter
{
    private JwtSecurityTokenHandler tokenHandler = new();
    private readonly Role requiredRole;

    public RequiresRole(Role requiredRole)
    {
        this.requiredRole = requiredRole;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        StringValues cookies = context.HttpContext.Request.Headers.Cookie; // Get cookie headers
        string? rawJwt = cookies.FirstOrDefault(c => c.StartsWith("jwt"))?.Remove(0, 4); // Fetch jwt cookie

        if (rawJwt == null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(rawJwt);
        Claim? roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        
        if (roleClaim == null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }
    }

    /*public override void OnActionExecuting(ActionExecutingContext context)
    {
        string? rawToken = context.HttpContext.Request.Cookies.FirstOrDefault(p => p.Key == "jwt").Value;
        if (rawToken == null) return;

        JwtSecurityToken token = tokenHandler.ReadToken(rawToken) as JwtSecurityToken;
        Claim claim = token.Claims.First(c => c.ValueType == ClaimTypes.Role);
        bool success = Enum.TryParse<Role>(claim.Value, out Role role);

        if (role != requiredRole) return;
        base.OnActionExecuting(context);
    }*/
}
