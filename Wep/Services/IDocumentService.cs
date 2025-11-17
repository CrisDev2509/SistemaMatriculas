using Wep.Models.Document;

namespace Wep.Services;

public interface IDocumentService
{
    Task<List<DocumentDto>> GetDocumentsByEnrollmentAsync(Guid enrollmentId);

    Task<DocumentDto> UploadDocumentAsync(UploadDocumentDto document);

    Task<(Stream FileStream, string ContentType, string FileName)> DownloadDocumentAsync(Guid documentId);

    Task DeleteDocumentAsync(Guid documentId);

}