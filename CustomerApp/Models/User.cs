using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Models;

public enum Role
{
    Customer,
    Driver,
    Manager
}

public class User
{
    public int Id { get; set; }
    public HttpClient HttpClient { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; }
    public DateTime TokenExpiration { get; set; }
    public string RefreshToken { get; set; }
    public string AccessToken { get; set; }

    /// <summary>
    /// Checks whether token is not expired
    /// </summary>
    /// <returns>Whether token has expired or not</returns>
    public bool IsTokenValid()
    {
        return TokenExpiration.Subtract(DateTime.Now).TotalSeconds > 0;
    }
}

