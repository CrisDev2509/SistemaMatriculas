namespace Wep.Models.Payment;

public class PaymentDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PaymentState { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? Voucher { get; set; }
    public Guid EnrollmentId { get; set; }
}