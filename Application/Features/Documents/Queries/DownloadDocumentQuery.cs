using MediatR;

namespace Application.Features.Documents.Queries;

public record DownloadDocumentQuery(Guid DocumentId) : IRequest<DocumentFileResult>;

public record DocumentFileResult(Stream FileStream, string FileName, string ContentType);