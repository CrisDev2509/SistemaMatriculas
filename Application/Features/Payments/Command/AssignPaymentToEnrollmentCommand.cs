using Application.DTOs;
using MediatR;

namespace Application.Features.Payments.Command;

public record AssignPaymentToEnrollmentCommand : IRequest<PaymentDto>
{
    public Guid EnrollmentId { get; init; }
    public decimal Amount { get; init; }
    public string PaymentMethod { get; init; } = null!;
}