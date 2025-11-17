using Wep.Models.Document;
using Wep.Models.Payment;

namespace Wep.Models.Enrollment;

public class EnrollmentDto
{
    public Guid Id { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public string EnrollmentType { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string EnrollmentState { get; set; } = string.Empty;
    public Guid RepresentativeId { get; set; }
    public Guid ChildId { get; set; }
}

public class EnrollmentDetailDto : EnrollmentDto
{
    public PaymentDto? Payment { get; set; }
    public List<DocumentDto> Documents { get; set; } = new();
}

public class CreateEnrollmentModel
{
    public Guid RepresentativeId { get; set; }
    public Guid ChildId { get; set; }
    public string EnrollmentType { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
}

public class EnrollmentStatisticsDto
{
    public int TotalEnrollments { get; set; }
    public int PendingEnrollments { get; set; }
    public int UnderReviewEnrollments { get; set; }
    public int ApprovedEnrollments { get; set; }
    public int RejectedEnrollments { get; set; }
    public decimal TotalPaymentsAmount { get; set; }
    public int PaidPayments { get; set; }
    public int PendingPayments { get; set; }
}