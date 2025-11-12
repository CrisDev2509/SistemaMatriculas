using Domain.Exceptions;

namespace Domain.ValueObjects;

public class Dni
{
    public string Number { get; } = null!;

    private Dni() {}

    public Dni(string number)
    {
        if(string.IsNullOrWhiteSpace(number))
            throw new DomainException("El DNI no puede estar vacio");
        
        if(number.Length != 8 || !number.All(char.IsDigit))
            throw new DomainException("El DNI debe tener exactamente 8 digitos.");
        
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
    
    public static implicit operator Dni(string number) => new Dni(number);

    public static implicit operator string(Dni dni) => dni.Number;
}