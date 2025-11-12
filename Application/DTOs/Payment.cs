namespace Application.DTOs;

public record PaymentDto
{
    public Guid Id { get; init; }
    public decimal Amount { get; init; }
    public DateTime? PaymentDate { get; init; }
    public string PaymentState { get; init; } = null!;
    public string PaymentMethod { get; init; } = null!;
    public string? Voucher { get; init; }
    public Guid EnrollmentId { get; init; }
}