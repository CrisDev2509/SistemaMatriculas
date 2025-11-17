using Wep.Models.Enrollment;

namespace Wep.Services;

public interface IEnrollmentService
{
    Task<List<EnrollmentDto>> GetAllAsync();
    Task<EnrollmentDetailDto?> GetByIdAsync(Guid id);
    Task<List<EnrollmentDto>> GetPendingAsync();
    Task<List<EnrollmentDto>> GetByRepresentativeAsync(Guid representativeId);
    Task<EnrollmentDto?> CreateAsync(CreateEnrollmentModel model);
    Task<bool> SubmitForReviewAsync(Guid id);
    Task<bool> ApproveAsync(Guid id);
    Task<bool> RejectAsync(Guid id, string reason);
    Task<EnrollmentStatisticsDto?> GetStatisticsAsync();
}