using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.HasKey(m => m.MedicineId);

        builder.Property(m => m.MedicineName).IsRequired().HasMaxLength(150);

        builder.HasIndex(m => m.MedicineName).IsUnique();
    }
}
