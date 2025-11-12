using Domain.Enums;

namespace Domain.Events;

public record EnrollmentApprovedEvent(
    Guid EnrollmentId,
    Guid StudentId,
    Grade Grade,
    Section Section) : DomainEvent;