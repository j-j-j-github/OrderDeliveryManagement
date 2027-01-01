namespace OrderDelivery.API.Entities;

public class Delivery
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? DeliveryPersonId { get; set; }
    public int? AssignedByAdminId { get; set; }
    public string Status { get; set; } = "Unassigned";
    public string? DeliveryPinHash { get; set; }
    public DateTimeOffset? PinExpiresAt { get; set; }
    public int PinFailedAttempts { get; set; }
    public DateTimeOffset? PinVerifiedAt { get; set; }
    public DateTimeOffset? AssignedAt { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Order Order { get; set; } = null!;
    public User? DeliveryPerson { get; set; }
    public User? AssignedByAdmin { get; set; }
    public ICollection<DeliveryStatusHistory> StatusHistory { get; set; } = new List<DeliveryStatusHistory>();
}
