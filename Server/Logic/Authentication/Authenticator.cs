using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Models;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Server.Logic.Authentication;

public class Authenticator
{
    private const int REFRESH_TOKEN_LENGTH = 32; // length of refresh token in bytes
    private const int REFRESH_TOKEN_EXPIRATION = 1; // after how many days the refresh token will be expired
    private const int ACCESS_TOKEN_EXPIRATION = 5; // time in minutes after the creation of an access token at which it will become invalidated

    private readonly DeliveryServiceContext deliveryServiceContext;
    private readonly ConfigurationManager configurationManager;
    private readonly JwtSecurityTokenHandler tokenHandler;

    public Authenticator(DeliveryServiceContext deliveryServiceContext, ConfigurationManager configurationManager)
    {
        this.deliveryServiceContext = deliveryServiceContext;
        this.configurationManager = configurationManager;
        tokenHandler = new JwtSecurityTokenHandler();
    }


    // Creates Access & Refresh token for specified user
    public async Task<Tokens?> CreateToken(User user)
    {
        string accessToken = GenerateAccessToken(user);
        string refreshToken = GenerateRefreshToken();

        await SaveRefreshToken(user, refreshToken);
        
        return new Tokens { AccessToken = accessToken, RefreshToken = refreshToken };
    }


    // Returns a new access token if provided a valid refresh token
    public async Task<Tokens?> RefreshToken(Tokens tokens)
    {
        JwtSecurityToken? accessToken = tokenHandler.ReadToken(tokens.AccessToken) as JwtSecurityToken;
        _ = int.TryParse(accessToken?.Claims.First(c => c.Type == "Id").Value, out int userId);

        User? user = await deliveryServiceContext.Users.FindAsync(userId);
        if (user == null || !IsRefreshTokenValid(user, tokens.RefreshToken)) return null; // Exit if invalid user id or refresh token

        return await CreateToken(user);
    }


    // Verifies input credentials are correct with data stored in the Database
    // Returns true for correct credentials
    public async Task<User?> VerifyCredentials(UserCredentials credentials)
    {
        User? user = await deliveryServiceContext.Users.FirstOrDefaultAsync(u => u.Email == credentials.Email);
        if (user != null && user.PasswordHash == credentials.Password) return user;
        return null;
    }


    // Generates an access token
    // Returns a jwt token containing user claims
    private string GenerateAccessToken(User user)
    {
        byte[]? key = Encoding.ASCII.GetBytes(configurationManager["Jwt:Key"]);
        if (key == null) return null;

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            // Payload for the token
            Subject = new ClaimsIdentity(new[] {
                new Claim("Id", user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(ACCESS_TOKEN_EXPIRATION),
            Issuer = configurationManager["Jwt:Issuer"],
            Audience = configurationManager["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    // Generates a refresh token
    // Returns a Base64 encoded cryptographically strong random sequence of values
    private static string GenerateRefreshToken()
    {
        byte[] randomNumber = new byte[REFRESH_TOKEN_LENGTH];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }


    // Will save provided refresh token to user's record in the database
    // Returns true upon success and false upon failure
    private async Task<bool> SaveRefreshToken(User user, string refreshToken)
    {
        user.RefreshToken = refreshToken;
        user.TokenExpiration = DateTime.UtcNow.AddDays(REFRESH_TOKEN_EXPIRATION);
        deliveryServiceContext.Update(user);

        try
        {
            await deliveryServiceContext.SaveChangesAsync();
            return true;
        } catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return false;
        }
    }


    // Returns true if refresh token is valid for a user
    private static bool IsRefreshTokenValid(User user, string refreshToken)
    {
        return user.RefreshToken == refreshToken && user.TokenExpiration.Subtract(DateTime.Now).TotalSeconds >= 0;
    }
}
