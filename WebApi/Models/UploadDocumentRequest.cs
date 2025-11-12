using Microsoft.AspNetCore.Mvc;

namespace WebApi.Models;

public class UploadDocumentRequest
{
    [FromForm(Name = "enrollmentId")]
    public Guid EnrollmentId { get; set; }

    [FromForm(Name = "documentType")]
    public string DocumentType { get; set; }

    [FromForm(Name = "file")]
    public IFormFile File { get; set; }
}