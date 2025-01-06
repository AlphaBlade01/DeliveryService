using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Models;

public class ConversationEntity
{
    public int ConversationId { get; set; }
    public int CustomerUserId { get; set; }
    public int DriverUserId { get; set; }
    public int CustomerId { get; set; }
    public int DriverId { get; set; }
    public User CustomerUser { get; set; }
    public User DriverUser { get; set; }
}
