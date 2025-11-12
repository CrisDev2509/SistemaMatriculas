using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Entities;

public class User : BaseAuditableEntity, IAggregateRoot
{
    private User() { }
    
    private User(string name, string surname, Dni dni, Email email, 
                 GenderType gender, RoleType role, Guid? representativeId = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Surname = surname;
        Dni = dni;
        Email = email;
        Gender = gender;
        Role = role;
        RepresentativeId = representativeId;
        _children = new List<User>();
    }
    
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Surname { get; private set; } = null!;
    public Dni Dni { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public Phone? Phone { get; private set; }
    public GenderType Gender { get; private set; }
    public RoleType Role { get; private set; }
    
    // Relationship
    public Guid? RepresentativeId { get; private set; }
    
    private readonly List<User> _children = new();
    public IReadOnlyCollection<User> Children => _children.AsReadOnly();
    
    public Account? Account { get; private set; }
    
    // Factory Methods
    public static User CreateStudent(string name, string surname, Dni dni, 
                                     Email email, GenderType gender, Guid representativeId)
    {
        return new User(name, surname, dni, email, gender, RoleType.Children, representativeId);
    }
    
    public static User CreateRepresentative(string name, string surname, Dni dni, 
                                           Email email, GenderType gender)
    {
        return new User(name, surname, dni, email, gender, RoleType.Representative);
    }
    
    public static User CreateAdministrator(string name, string surname, Dni dni, 
        Email email, GenderType gender)
    {
        return new User(name, surname, dni, email, gender, RoleType.Administrator);
    }
    
    // Business Methods
    public void UpdateContactInfo(Email email, Phone? phone)
    {
        Email = email;
        Phone = phone;
    }
    
    public void AddChild(User child)
    {
        if (Role != RoleType.Representative)
            throw new DomainException("Solo los representantes pueden tener hijos asociados");
            
        if (child.Role != RoleType.Children)
            throw new DomainException("Solo se pueden agregar estudiantes como hijos");
            
        _children.Add(child);
    }
    
    public void CreateAccount(string username, string hashedPassword)
    {
        if (Account != null)
            throw new DomainException("El usuario ya tiene una cuenta");
            
        Account = Account.Create(Id, username, hashedPassword);
    }
}