using FluentValidation.Results;

namespace Application.Common.Exceptions;

public class ValidationException() : Exception("Una o mas validaciones de fallas han ocurrido")
{
    public Dictionary<string, string[]> Errors { get; } = null!;

    public ValidationException(IEnumerable<ValidationFailure> failures) : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}