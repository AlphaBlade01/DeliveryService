namespace ManagerApp.Models;

public enum OrderStatus
{
    PaymentPending,
    Processing,
    OutForDelivery,
    HeadingTowardsDest,
    Delivered,
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? DriverId { get; set; }
    public int ProductId { get; set; }
    public OrderStatus Status { get; set; }
    public float TotalCost { get; set; }
    public DateTime PlacementDate { get; set; }
    public DateTime? ExpectedArrival { get; set; }
    public Product? Product { get; set; }
    public Driver? Driver { get; set; }
    public Customer? Customer { get; set; }
}
