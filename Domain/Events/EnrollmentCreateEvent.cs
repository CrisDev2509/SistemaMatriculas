using Domain.Enums;

namespace Domain.Events;

public record EnrollmentCreateEvent
(
    Guid EnrollmentId,
    Guid RepresentativeId,
    Guid ChildId,
    Grade grade
) : DomainEvent;