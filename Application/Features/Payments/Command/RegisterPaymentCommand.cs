using Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.Payments.Command;

public record RegisterPaymentCommand : IRequest<PaymentDto>
{
    public Guid PaymentId { get; init; }
    public IFormFile VoucherFile { get; init; } = null!;
}