using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NEXORA.Domain.Entities;

namespace NEXORA.Infrastructure.Configurations;

public class PositionConfiguration:IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");
        
        builder.HasKey(p=>p.PositionId).HasName("position_id");
        builder.Property(p=>p.Name).IsRequired().HasMaxLength(100).HasColumnName("name");
        builder.Property(p=>p.Description).IsRequired(false).HasColumnName("description").HasColumnType("text");
        builder.Property(p=>p.Status).IsRequired().HasMaxLength(20).HasColumnName("status");

        builder.HasIndex(p => p.Name).IsUnique(true);
    }
}