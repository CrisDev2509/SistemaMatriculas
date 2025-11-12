namespace Application.Common.Exceptions;

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException() : base("Acceso prohibido"){}
    public ForbiddenAccessException(string message) : base(message){}
}