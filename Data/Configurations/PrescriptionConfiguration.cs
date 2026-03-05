using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.HasKey(p => p.PrescriptionId);

        builder.Property(p => p.Dosage).HasMaxLength(50);
        builder.Property(p => p.Frequency).HasMaxLength(50);
        builder.Property(p => p.Route).HasMaxLength(50);
        builder.Property(p => p.Instructions).HasMaxLength(200);

        builder.HasOne(p => p.Consultation)
            .WithMany(c => c.Prescriptions)
            .HasForeignKey(p => p.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Medicine)
            .WithMany(m => m.Prescriptions)
            .HasForeignKey(p => p.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
