using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Models;

namespace Server.Logic.Authentication;

public class Authenticator
{
    private readonly DeliveryServiceContext deliveryServiceContext;
    private readonly ConfigurationManager configurationManager;

    public Authenticator(DeliveryServiceContext _deliveryServiceContext, ConfigurationManager configurationManager)
    {
        deliveryServiceContext = _deliveryServiceContext;
        this.configurationManager = configurationManager;
    }

    // Creates Access & Refresh token for specified user
    public async Task<Tokens?> CreateToken(UserCredentials credentials)
    {
        User? user = await VerifyCredentials(credentials);
        if (user == null) return null;

        return null; // Unimplemented
    }

    // Verifies input credentials are correct with data stored in the Database
    // Returns true for correct credentials
    private async Task<User?> VerifyCredentials(UserCredentials credentials)
    {
        User? user = await deliveryServiceContext.Users.FirstOrDefaultAsync(u => u.Email == credentials.Email);
        if (user != null && user.PasswordHash == credentials.Password) return user;
        return null;
    }
}
