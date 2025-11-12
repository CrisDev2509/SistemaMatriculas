namespace Domain.Events;

public record PaymentCompletedEvent(
    Guid PaymentId,
    Guid EnrollmentId,
    decimal Amount,
    string Voucher) :  DomainEvent;