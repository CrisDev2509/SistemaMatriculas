using System.Reflection;
using Application.Common.Interfaces;
using Domain.Entities;
using Infraestructure.Percistence.Interseptors;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Percistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
private readonly AuditableEntityInterceptor _auditableEntityInterceptor;

public ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    AuditableEntityInterceptor auditableEntityInterceptor) : base(options)
{
    _auditableEntityInterceptor = auditableEntityInterceptor;
}

public DbSet<User> Users => Set<User>();
public DbSet<Account> Accounts => Set<Account>();
public DbSet<Enrollment> Enrollments => Set<Enrollment>();
public DbSet<Payment> Payments => Set<Payment>();
public DbSet<Document> Documents => Set<Document>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Aplicar todas las configuraciones del assembly
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
}

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.AddInterceptors(_auditableEntityInterceptor);
}

public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    return await base.SaveChangesAsync(cancellationToken);
}
}