using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Percistence.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnrollmentDate)
            .IsRequired();

        builder.Property(e => e.EnrollmentType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.Grade)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.Section)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.EnrollmentState)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // Relationships
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.RepresentativeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.ChildId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Enrollment -> Payment (One-to-One)
        builder.HasOne(e => e.Payment)
            .WithOne(p => p.Enrollment)
            .HasForeignKey<Payment>(p => p.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship: Enrollment -> Documents (One-to-Many)
        builder.HasMany(e => e.Documents)
            .WithOne(d => d.Enrollment)
            .HasForeignKey(d => d.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Auditable fields
        builder.Property(e => e.Created)
            .IsRequired();

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(100);

        builder.Property(e => e.CreatedBy);

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(100);
    }
}