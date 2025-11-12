using Application.Common.Interfaces;
using Application.Features.Enrollments.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class GetEnrollmentStatisticsHandler : IRequestHandler<GetEnrollmentStatisticsQuery, EnrollmentStatisticsDto>
{
    private readonly IApplicationDbContext _context;

    public GetEnrollmentStatisticsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentStatisticsDto> Handle(GetEnrollmentStatisticsQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Payment)
            .ToListAsync(cancellationToken);

        var payments = enrollments
            .Where(e => e.Payment != null)
            .Select(e => e.Payment!)
            .ToList();

        return new EnrollmentStatisticsDto
        {
            TotalEnrollments = enrollments.Count,
            PendingEnrollments = enrollments.Count(e => e.EnrollmentState == EnrollmentState.Pending),
            UnderReviewEnrollments = enrollments.Count(e => e.EnrollmentState == EnrollmentState.Pending),
            ApprovedEnrollments = enrollments.Count(e => e.EnrollmentState == EnrollmentState.Approved),
            RejectedEnrollments = enrollments.Count(e => e.EnrollmentState == EnrollmentState.Rejected),
            TotalPaymentsAmount = payments.Sum(p => p.Amount),
            PaidPayments = payments.Count(p => p.PaymentState == PaymentState.Paid),
            PendingPayments = payments.Count(p => p.PaymentState == PaymentState.Pending)
        };
    }
}