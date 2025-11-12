using Domain.Common;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Domain.Entities;

public class Account : BaseAuditableEntity
{
    private Account() { }
    
    private Account(Guid userId, string username, string hashedPassword)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Username = username;
        PasswordHash = hashedPassword;
    }
    
    public Guid Id { get; private set; }
    public string Username { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!; // Renombrado
    public DateTime? LastLogin { get; private set; }
    
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    
    internal static Account Create(Guid userId, string username, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("El username es requerido");
            
        return new Account(userId, username, hashedPassword);
    }
    
    public void UpdateLastLogin()
    {
        LastLogin = DateTime.UtcNow;
    }
    
    public void ChangePassword(string newHashedPassword)
    {
        PasswordHash = newHashedPassword;
    }
}