using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.IdentityModel.Tokens;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Server.Data.Contexts;
using Server.Data.Migrations;
using Server.Data.Models;
using Server.Logic.Authentication.Models;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Server.Logic.Services;

public class AuthenticationService
{
    public static string ACCESS_TOKEN_KEY = "access";

    private const int REFRESH_TOKEN_LENGTH = 32; // length of refresh token in bytes
    private const int REFRESH_TOKEN_EXPIRATION = 1; // after how many days the refresh token will be expired
    private const int ACCESS_TOKEN_EXPIRATION = 5; // time in minutes after the creation of an access token at which it will become invalidated

    private readonly DeliveryServiceContext deliveryServiceContext;
    private readonly IConfiguration configurationManager;
    private static readonly JwtSecurityTokenHandler tokenHandler = new();

    public AuthenticationService(DeliveryServiceContext deliveryServiceContext, IConfiguration configurationManager)
    {
        this.deliveryServiceContext = deliveryServiceContext;
        this.configurationManager = configurationManager;
    }


    /// <summary>
    /// Creates Access & Refresh token for specified user
    /// </summary>
    /// <param name="user">The user to generate token pairs for</param>
    /// <returns>Access & Refresh tokens</returns>
    public async Task<Tokens> CreateToken(User user)
    {
        string accessToken = GenerateAccessToken(user);
        string refreshToken = GenerateRefreshToken();

        await SaveRefreshToken(user, refreshToken);

        return new Tokens { AccessToken = accessToken, RefreshToken = refreshToken };
    }


    /// <summary>
    /// Returns a new access token if provided a valid refresh token
    /// </summary>
    /// <param name="tokens">Tokens to refresh</param>
    /// <returns>New set of Access & Refresh tokens</returns>
    public async Task<Tokens?> RefreshTokens(Tokens tokens)
    {
        JwtSecurityToken? accessToken = tokenHandler.ReadToken(tokens.AccessToken) as JwtSecurityToken;
        _ = int.TryParse(accessToken?.Claims.First(c => c.Type == "Id").Value, out int userId);

        User? user = await deliveryServiceContext.Users.FindAsync(userId);
        if (user == null || !IsRefreshTokenValid(user, tokens.RefreshToken)) return null; // Exit if invalid user id or refresh token

        return await CreateToken(user);
    }


    /// <summary>
    /// Verifies input credentials are correct with data stored in the Database
    /// </summary>
    /// <param name="credentials">Credentials to validate</param>
    /// <returns>User if credentials are correct</returns>
    public async Task<User?> VerifyCredentials(UserCredentials credentials)
    {
        User? user = await deliveryServiceContext.Users.FirstOrDefaultAsync(u => u.Email == credentials.Email);
        if (user != null && user.PasswordHash == credentials.Password) return user;
        return null;
    }

    /// <summary>
    /// Fetches user id of authenticated user in a http request
    /// </summary>
    /// <param name="context">http context of the request</param>
    /// <returns>user id of authenticated user</returns>
    public static int GetUserIdFromContext(HttpContext context)
    {
        string rawToken = context.Request.Cookies.First(c => c.Key == ACCESS_TOKEN_KEY).Value;
        JwtSecurityToken token = tokenHandler.ReadJwtToken(rawToken);
        int userId = int.Parse(token.Claims.First(c => c.Type == "id").Value);
        return userId;
    }

    /// <summary>
    /// Generates an access token for a specific user
    /// </summary>
    /// <param name="user">User to generate token for</param>
    /// <returns>JWT token containing appropriate claims to identify the user</returns>
    private string GenerateAccessToken(User user)
    {
        byte[] key = Encoding.ASCII.GetBytes(configurationManager["Jwt:Key"]); // Get custom set jwt key

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            // Payload for the token - adds user identity
            Subject = new ClaimsIdentity(new[] {
                new Claim("id", user.Id.ToString()),
                new Claim("name", user.Name.ToString()),
                new Claim("email", user.Email),
                new Claim("role", user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(ACCESS_TOKEN_EXPIRATION), // Set to expire after set time has passed
            Issuer = configurationManager["Jwt:Issuer"],
            Audience = configurationManager["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    /// <summary>
    /// Generates a refresh token
    /// </summary>
    /// <returns>Base64 cryptographically encoded refresh token</returns>
    private static string GenerateRefreshToken()
    {
        // Generate a list of cryptographically strong random numbers
        byte[] randomNumber = new byte[REFRESH_TOKEN_LENGTH];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        // Convert list to string and return
        return Convert.ToBase64String(randomNumber);
    }


    /// <summary>
    /// Saves user's refresh token to the database
    /// </summary>
    /// <param name="user">The user who the refresh token was generated for</param>
    /// <param name="refreshToken">Generated refresh token</param>
    /// <returns>Whether it was completed successfully</returns>
    private async Task<bool> SaveRefreshToken(User user, string refreshToken)
    {
        // Update user model with new info
        user.RefreshToken = refreshToken;
        user.TokenExpiration = DateTime.UtcNow.AddDays(REFRESH_TOKEN_EXPIRATION);
        deliveryServiceContext.Update(user);

        try
        { // Save changes and return whether it was successful
            await deliveryServiceContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return false;
        }
    }


    /// <summary>
    /// Checks whether refresh token is valid
    /// </summary>
    /// <param name="user">User who the refresh token was supplied by</param>
    /// <param name="refreshToken">Refresh token to check</param>
    /// <returns>Whether it was valid</returns>
    private static bool IsRefreshTokenValid(User user, string refreshToken)
    {
        return user.RefreshToken == refreshToken && DateTime.Now.Subtract(user.TokenExpiration).TotalSeconds >= 0;
    }
}
