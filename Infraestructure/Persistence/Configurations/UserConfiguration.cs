using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Percistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Surname)
            .IsRequired()
            .HasMaxLength(100);

        // Value Object: Dni
        builder.OwnsOne(u => u.Dni, dni =>
        {
            dni.Property(d => d.Number)
                .HasColumnName("Dni")
                .IsRequired()
                .HasMaxLength(8);

            dni.HasIndex(d => d.Number)
                .IsUnique();
        });

        // Value Object: Email
        builder.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.EmailAddress)
                .HasColumnName("Email")
                .IsRequired()
                .HasMaxLength(200);

            email.HasIndex(e => e.EmailAddress)
                .IsUnique();
        });

        // Value Object: Phone (nullable)
        builder.OwnsOne(u => u.Phone, phone =>
        {
            phone.Property(p => p.Number)
                .HasColumnName("Phone")
                .HasMaxLength(9);
        });

        builder.Property(u => u.Gender)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // Relationship: Representative -> Children
        builder.HasMany(u => u.Children)
            .WithOne()
            .HasForeignKey(u => u.RepresentativeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: User -> Account (One-to-One)
        builder.HasOne(u => u.Account)
            .WithOne(a => a.User)
            .HasForeignKey<Account>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Auditable fields
        builder.Property(u => u.Created)
            .IsRequired();

        builder.Property(u => u.CreatedBy)
            .HasMaxLength(100);

        builder.Property(u => u.Updated);

        builder.Property(u => u.UpdatedBy)
            .HasMaxLength(100);
    }
}