using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Enrollments.Commands;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class ApprovedEnrollmentHandler : IRequestHandler<ApprovedEnrollmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public ApprovedEnrollmentHandler(IApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<Unit> Handle(ApprovedEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments.Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == request.enrollmentId, cancellationToken);
        
        if(enrollment is null)
            throw new NotFoundException(nameof(Enrollment), request.enrollmentId);
        
        enrollment.Approve();
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}