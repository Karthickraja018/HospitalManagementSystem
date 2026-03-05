using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class DoctorDepartmentConfiguration : IEntityTypeConfiguration<DoctorDepartment>
{
    public void Configure(EntityTypeBuilder<DoctorDepartment> builder)
    {
        builder.HasKey(dd => dd.Id);

        builder.HasIndex(dd => new { dd.DoctorId, dd.DepartmentId }).IsUnique();

        builder.HasOne(dd => dd.Doctor)
            .WithMany(d => d.DoctorDepartments)
            .HasForeignKey(dd => dd.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(dd => dd.Department)
            .WithMany(d => d.DoctorDepartments)
            .HasForeignKey(dd => dd.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
