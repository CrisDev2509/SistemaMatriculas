using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Domain.Entities;

public class Document : BaseAuditableEntity
{
    private Document() { }
    
    private Document(Guid enrollmentId, string name, string extension, 
        string path, DocumentType type)
    {
        Id = Guid.NewGuid();
        EnrollmentId = enrollmentId;
        Name = name;
        Extension = extension;
        Path = path;
        Type = type;
    }
    
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Extension { get; private set; } = null!;
    public string Path { get; private set; } = null!;
    public DocumentType Type { get; private set; }
    
    public Guid EnrollmentId { get; private set; }
    public Enrollment Enrollment { get; private set; } = null!;
    
    internal static Document Create(Guid enrollmentId, string name, 
        string extension, string path, DocumentType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del documento es requerido");
            
        return new Document(enrollmentId, name, extension, path, type);
    }
}