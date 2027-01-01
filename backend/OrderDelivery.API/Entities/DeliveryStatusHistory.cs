namespace OrderDelivery.API.Entities;

public class DeliveryStatusHistory
{
    public int Id { get; set; }
    public int DeliveryId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;

    public Delivery Delivery { get; set; } = null!;
    public User ChangedByUser { get; set; } = null!;
}
