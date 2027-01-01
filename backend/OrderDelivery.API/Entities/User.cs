namespace OrderDelivery.API.Entities;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Role Role { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<OrderStatusHistory> OrderStatusChanges { get; set; } = new List<OrderStatusHistory>();
    public ICollection<Delivery> AssignedDeliveries { get; set; } = new List<Delivery>();
    public ICollection<Delivery> DeliveriesAssignedByAdmin { get; set; } = new List<Delivery>();
    public ICollection<DeliveryStatusHistory> DeliveryStatusChanges { get; set; } = new List<DeliveryStatusHistory>();
    public ICollection<Payment> RecordedPayments { get; set; } = new List<Payment>();
}
