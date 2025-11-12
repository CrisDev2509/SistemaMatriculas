using MediatR;

namespace Application.Features.Enrollments.Commands;

public record ApprovedEnrollmentCommand(Guid enrollmentId) : IRequest<Unit>;