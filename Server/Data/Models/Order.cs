using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data.Models;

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
    [Key]
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public int? DriverId { get; set; }
    public OrderStatus Status { get; set; }
    public float TotalCost { get; set; }
    public DateTime PlacementDate { get; set; }
    public DateTime? ExpectedArrival { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer Customer { get; set; }

    [ForeignKey(nameof(DriverId))]
    public virtual Driver Driver { get; set; }
}
