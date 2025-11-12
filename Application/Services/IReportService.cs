namespace Aplication.Services;

public interface IReportService
{
    Task<byte[]> GenerateEnrollmentReport(Guid enrollmentId);
}