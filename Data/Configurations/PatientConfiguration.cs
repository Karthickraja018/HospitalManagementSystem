using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.PatientId);

        builder.HasIndex(p => p.UserId).IsUnique();
        builder.HasIndex(p => p.MRN).IsUnique();

        builder.Property(p => p.MRN).IsRequired().HasMaxLength(50);
        builder.Property(p => p.FullName).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Gender).HasMaxLength(20);
        builder.Property(p => p.PhoneNumber).HasMaxLength(20);
        builder.Property(p => p.BloodGroup).HasMaxLength(10);
        builder.Property(p => p.EmergencyContact).HasMaxLength(20);
        builder.Property(p => p.IsDeleted).HasDefaultValue(false);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Address)
            .WithMany()
            .HasForeignKey(p => p.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
