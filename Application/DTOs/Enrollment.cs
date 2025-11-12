namespace Application.DTOs;

public record EnrollmentDto
{
    public Guid Id { get; init; }
    public DateTime EnrollmentDate { get; init; }
    public string EnrollmentType { get; init; } = null!;
    public string Grade { get; init; } = null!;
    public string Section { get; init; } = null!;
    public string EnrollmentState { get; init; } = null!;
    public Guid RepresentativeId { get; init; }
    public Guid ChildId { get; init; }
}

public record EnrollmentDetailDto : EnrollmentDto
{
    public PaymentDto? Payment { get; init; }
    public List<DocumentDto> Documents { get; init; } = new();
}