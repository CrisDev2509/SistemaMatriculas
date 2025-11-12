using Domain.Exceptions;

namespace Domain.ValueObjects;

public class Phone
{
    public string Number { get; } = null!;
    
    private Phone() { }

    public Phone(string number)
    {
        if(number.Length != 9 || !number.All(char.IsDigit))
            throw new DomainException("El número de telefono debe ser 9 digitos.");
        
        Number = number;
    }
    
    public override bool Equals(object? obj)
    {
        if(obj is not Dni other)
            return false;
        return Number == other.Number;
    }
    
    public override int GetHashCode() => Number.GetHashCode();
    
    public override string ToString() => Number;
    
    public static implicit operator Phone(string number) => new Phone(number);

    public static implicit operator string(Phone phone) => phone.Number;
}