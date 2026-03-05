using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class AppointmentStatusConfiguration : IEntityTypeConfiguration<AppointmentStatus>
{
    public void Configure(EntityTypeBuilder<AppointmentStatus> builder)
    {
        builder.HasKey(s => s.StatusId);

        builder.Property(s => s.StatusName).IsRequired().HasMaxLength(50);

        builder.HasIndex(s => s.StatusName).IsUnique();
    }
}
