using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.HasKey(c => c.ConsultationId);

        builder.HasIndex(c => c.AppointmentId).IsUnique();

        builder.Property(c => c.ChiefComplaint).HasMaxLength(1000);
        builder.Property(c => c.Examination).HasMaxLength(1000);
        builder.Property(c => c.DiagnosisNotes).HasMaxLength(500);
        builder.Property(c => c.TreatmentPlan).HasMaxLength(1000);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(c => c.Appointment)
            .WithOne(a => a.Consultation)
            .HasForeignKey<Consultation>(c => c.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ICDCode)
            .WithMany(i => i.Consultations)
            .HasForeignKey(c => c.ICDId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
