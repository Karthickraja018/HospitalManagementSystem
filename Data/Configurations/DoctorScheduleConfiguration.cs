using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.HasKey(s => s.ScheduleId);

        builder.Property(s => s.SlotDurationMinutes).HasDefaultValue(15);
        builder.Property(s => s.IsActive).HasDefaultValue(true);

        builder.HasOne(s => s.Doctor)
            .WithMany(d => d.DoctorSchedules)
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
