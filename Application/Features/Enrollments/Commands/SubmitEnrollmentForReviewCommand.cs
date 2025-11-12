using MediatR;

namespace Application.Features.Enrollments.Commands;

public record SubmitEnrollmentForReviewCommand(Guid EnrollmentId) : IRequest<Unit>;