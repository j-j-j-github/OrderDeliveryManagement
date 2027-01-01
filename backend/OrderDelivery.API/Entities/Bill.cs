namespace OrderDelivery.API.Entities;

public class Bill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; } = 0.00m;
    public decimal DeliveryFee { get; set; } = 0.00m;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Unpaid";
    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;

    public Order Order { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
