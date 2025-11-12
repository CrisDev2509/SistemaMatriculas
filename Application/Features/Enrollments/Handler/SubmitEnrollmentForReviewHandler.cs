using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Enrollments.Commands;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class SubmitEnrollmentForReviewHandler : IRequestHandler<SubmitEnrollmentForReviewCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public SubmitEnrollmentForReviewHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(SubmitEnrollmentForReviewCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);

        if (enrollment == null)
            throw new NotFoundException(nameof(Enrollment), request.EnrollmentId);

        enrollment.SubmitForReview();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}