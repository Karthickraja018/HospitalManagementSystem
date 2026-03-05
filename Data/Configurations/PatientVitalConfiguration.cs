using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class PatientVitalConfiguration : IEntityTypeConfiguration<PatientVital>
{
    public void Configure(EntityTypeBuilder<PatientVital> builder)
    {
        builder.HasKey(v => v.VitalId);

        builder.Property(v => v.Temperature_C).HasColumnType("decimal(4,2)");
        builder.Property(v => v.Weight_KG).HasColumnType("decimal(5,2)");
        builder.Property(v => v.RecordedAt).HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(v => v.Patient)
            .WithMany(p => p.PatientVitals)
            .HasForeignKey(v => v.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Consultation)
            .WithMany(c => c.PatientVitals)
            .HasForeignKey(v => v.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
