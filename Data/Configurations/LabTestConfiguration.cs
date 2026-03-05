using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class LabTestConfiguration : IEntityTypeConfiguration<LabTest>
{
    public void Configure(EntityTypeBuilder<LabTest> builder)
    {
        builder.HasKey(l => l.LabTestId);

        builder.Property(l => l.TestName).IsRequired().HasMaxLength(150);

        builder.HasIndex(l => l.TestName).IsUnique();
    }
}
