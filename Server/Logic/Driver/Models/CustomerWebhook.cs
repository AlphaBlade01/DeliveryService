namespace Server.Logic.Driver.Models;

public class CustomerWebhook
{
    public required string CallbackUrl { get; set; }
    public required int DriverId { get; set; }
}
