using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Payments.Command;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Payments.Handler;

public class AssignPaymentToEnrollmentHandler: IRequestHandler<AssignPaymentToEnrollmentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AssignPaymentToEnrollmentHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaymentDto> Handle(AssignPaymentToEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Payment)
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);

        if (enrollment == null)
            throw new NotFoundException(nameof(Enrollment), request.EnrollmentId);

        var paymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod);

        enrollment.AssignPayment(request.Amount, paymentMethod);

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PaymentDto>(enrollment.Payment);
    }
}