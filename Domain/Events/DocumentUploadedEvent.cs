using Domain.Enums;

namespace Domain.Events;

public record DocumentUploadedEvent(
    Guid DocumentId,
    Guid EnrollmentId,
    DocumentType DocumentType) :  DomainEvent;