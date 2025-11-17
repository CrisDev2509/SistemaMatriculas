namespace Wep.Models.Document;

public class DocumentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public Guid EnrollmentId { get; set; }
    public string Url { get; set; } = string.Empty;
}

public class UploadDocumentDto
{
    public Guid EnrollmentId { get; set; }

    public string DocumentType { get; set; }
    public IFormFile File { get; set; }
}