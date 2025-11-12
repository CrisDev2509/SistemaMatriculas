using Domain.Common;
using Domain.Enums;
using Domain.Events;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Domain.Entities;

public class Enrollment : BaseAuditableEntity, IAggregateRoot
{
    private Enrollment() { }
    
    private Enrollment(Guid representativeId, Guid childId, 
                       EnrollmentType type, Grade grade, Section section)
    {
        Id = Guid.NewGuid();
        RepresentativeId = representativeId;
        ChildId = childId;
        EnrollmentType = type;
        Grade = grade;
        Section = section;
        EnrollmentDate = DateTime.UtcNow;
        EnrollmentState = EnrollmentState.Pending;
        _documents = new List<Document>();
    }
    
    public Guid Id { get; private set; }
    public DateTime EnrollmentDate { get; private set; }
    public EnrollmentType EnrollmentType { get; private set; }
    public Grade Grade { get; private set; }
    public Section Section { get; private set; }
    public EnrollmentState EnrollmentState { get; private set; }
    
    public Guid RepresentativeId { get; private set; }
    public Guid ChildId { get; private set; }
    
    public Payment? Payment { get; private set; }
    
    private readonly List<Document> _documents = new();
    public IReadOnlyCollection<Document> Documents => _documents.AsReadOnly();
    
    // Factory Method
    public static Enrollment Create(Guid representativeId, Guid childId,
                                    EnrollmentType type, Grade grade, Section section)
    {
        var enrollment = new Enrollment()
        {
            Id = Guid.NewGuid(),
            RepresentativeId = representativeId,
            ChildId = childId,
            Grade = grade,
            Section = section,
            EnrollmentType = type,
            EnrollmentState = EnrollmentState.Pending,
            EnrollmentDate = DateTime.UtcNow
        };
        
        enrollment.AddDomainEvent(new EnrollmentCreateEvent(enrollment.Id, representativeId, childId, grade));
        
        return enrollment; 
    }
    
    // Business Methods
    public void AddDocument(string name, string extension, string path, DocumentType type)
    {
        if (EnrollmentState == EnrollmentState.Approved)
            throw new DomainException("No se pueden agregar documentos a una matrícula aprobada");
            
        var document = Document.Create(Id, name, extension, path, type);
        _documents.Add(document);
    }
    
    public void Approve()
    {
        if (EnrollmentState != EnrollmentState.Pending)
            throw new DomainException("Solo se pueden aprobar matrículas en revisión");
            
        if (!_documents.Any())
            throw new DomainException("Debe haber al menos un documento");
            
        EnrollmentState = EnrollmentState.Approved;
        
        AddDomainEvent(new EnrollmentApprovedEvent(Id, ChildId, Grade, Section));
    }
    
    public void Reject(string reason)
    {
        if (EnrollmentState == EnrollmentState.Approved)
            throw new DomainException("No se puede rechazar una matrícula aprobada");
            
        EnrollmentState = EnrollmentState.Rejected;
    }
    
    public void SubmitForReview()
    {
        if (EnrollmentState != EnrollmentState.Pending)
            throw new DomainException("Solo se pueden enviar matrículas pendientes");
            
        if (!_documents.Any())
            throw new DomainException("Debe cargar documentos antes de enviar");
            
        EnrollmentState = EnrollmentState.Pending;
    }
    
    public void AssignPayment(decimal amount, PaymentMethod method)
    {
        if (Payment != null)
            throw new DomainException("Ya existe un pago asignado");
            
        Payment = Payment.Create(Id, amount, method);
    }
}