namespace OrderDelivery.API.Entities;

public class Payment
{
    public int Id { get; set; }
    public int BillId { get; set; }
    public int? RecordedByUserId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string Status { get; set; } = "Recorded";
    public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Notes { get; set; }

    public Bill Bill { get; set; } = null!;
    public User? RecordedByUser { get; set; }
}
