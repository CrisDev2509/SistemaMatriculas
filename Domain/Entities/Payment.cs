using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Domain.Entities;

public class Payment : BaseAuditableEntity
{
    private Payment() { }
    
    private Payment(Guid enrollmentId, decimal amount, PaymentMethod method)
    {
        Id = Guid.NewGuid();
        EnrollmentId = enrollmentId;
        Amount = amount;
        PaymentMethod = method;
        PaymentState = PaymentState.Pending;
    }
    
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime? PaymentDate { get; private set; }
    public PaymentState PaymentState { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? Voucher { get; private set; }
    
    public Guid EnrollmentId { get; private set; }
    public Enrollment Enrollment { get; private set; } = null!;
    
    internal static Payment Create(Guid enrollmentId, decimal amount, PaymentMethod method)
    {
        if (amount <= 0)
            throw new DomainException("El monto debe ser mayor a 0");
            
        return new Payment(enrollmentId, amount, method);
    }
    
    public void RegisterPayment(string voucher)
    {
        if (PaymentState == PaymentState.Paid)
            throw new DomainException("El pago ya fue registrado");
            
        PaymentDate = DateTime.UtcNow;
        PaymentState = PaymentState.Paid;
        Voucher = voucher;
    }
    
    public void Cancel()
    {
        if (PaymentState == PaymentState.Paid)
            throw new DomainException("No se puede cancelar un pago completado");
            
        PaymentState = PaymentState.Refused;
    }
}