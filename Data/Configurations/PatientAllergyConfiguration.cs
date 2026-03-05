using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class PatientAllergyConfiguration : IEntityTypeConfiguration<PatientAllergy>
{
    public void Configure(EntityTypeBuilder<PatientAllergy> builder)
    {
        builder.HasKey(a => a.AllergyId);

        builder.Property(a => a.AllergenName).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Severity).HasMaxLength(50);
        builder.Property(a => a.Reaction).HasMaxLength(200);
        builder.Property(a => a.RecordedAt).HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(a => a.Patient)
            .WithMany(p => p.PatientAllergies)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
