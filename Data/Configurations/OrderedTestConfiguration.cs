using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class OrderedTestConfiguration : IEntityTypeConfiguration<OrderedTest>
{
    public void Configure(EntityTypeBuilder<OrderedTest> builder)
    {
        builder.HasKey(o => o.OrderedTestId);

        builder.Property(o => o.Status).HasMaxLength(50).HasDefaultValue("Pending");

        builder.HasOne(o => o.Consultation)
            .WithMany(c => c.OrderedTests)
            .HasForeignKey(o => o.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.LabTest)
            .WithMany(l => l.OrderedTests)
            .HasForeignKey(o => o.LabTestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
