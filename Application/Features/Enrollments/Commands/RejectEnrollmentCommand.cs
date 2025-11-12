using MediatR;

namespace Application.Features.Enrollments.Commands;

public record RejectEnrollmentCommand(Guid EnrollmentId, string Reason) : IRequest<Unit>;