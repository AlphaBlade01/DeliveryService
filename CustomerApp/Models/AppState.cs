using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Models;

public class AppState
{
    public const string API_BASE_URL = "http://192.168.0.100:5206/";
    public User? AuthenticatedUser { get; set; }
}
