using MediatR;

namespace Application.Features.Enrollments.Queries;

public record GetEnrollmentStatisticsQuery : IRequest<EnrollmentStatisticsDto>;

public record EnrollmentStatisticsDto
{
    public int TotalEnrollments { get; init; }
    public int PendingEnrollments { get; init; }
    public int UnderReviewEnrollments { get; init; }
    public int ApprovedEnrollments { get; init; }
    public int RejectedEnrollments { get; init; }
    public decimal TotalPaymentsAmount { get; init; }
    public int PaidPayments { get; init; }
    public int PendingPayments { get; init; }
}