using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagementSystem.Data.Configurations;

public class ICDCodeConfiguration : IEntityTypeConfiguration<ICDCode>
{
    public void Configure(EntityTypeBuilder<ICDCode> builder)
    {
        builder.HasKey(i => i.ICDId);

        builder.Property(i => i.Code).IsRequired().HasMaxLength(10);
        builder.Property(i => i.Description).IsRequired().HasMaxLength(500);

        builder.HasIndex(i => i.Code).IsUnique();
    }
}
