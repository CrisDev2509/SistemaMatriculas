namespace Application.DTOs;

public record DocumentDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Extension { get; init; } = null!;
    public string Path { get; init; } = null!;
    public string Type { get; init; } = null!;
    public Guid EnrollmentId { get; init; }
    public string Url { get; init; } = null!;
}