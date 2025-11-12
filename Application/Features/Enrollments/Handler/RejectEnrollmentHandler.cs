using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Enrollments.Commands;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class RejectEnrollmentHandler : IRequestHandler<RejectEnrollmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RejectEnrollmentHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(RejectEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);

        if (enrollment == null)
            throw new NotFoundException(nameof(Enrollment), request.EnrollmentId);

        enrollment.Reject(request.Reason);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}