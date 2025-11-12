using Application.DTOs;
using MediatR;

namespace Application.Features.Payments.Queries;

public record GetPaymentsByEnrollmentQuery(Guid EnrollmentId) : IRequest<PaymentDto?>;