using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Payments.Queries;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Payments.Handler;

public class GetPaymentByEnrollmentHandler : IRequestHandler<GetPaymentsByEnrollmentQuery, PaymentDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPaymentByEnrollmentHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaymentDto?> Handle(GetPaymentsByEnrollmentQuery request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.EnrollmentId == request.EnrollmentId, cancellationToken);

        return payment == null ? null : _mapper.Map<PaymentDto>(payment);
    }
}