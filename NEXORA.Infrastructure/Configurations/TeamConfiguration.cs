using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NEXORA.Domain.Entities;
using NEXORA.Domain.Enums;

namespace NEXORA.Infrastructure.Configurations;

public class TeamConfiguration:IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("team");
        builder.HasKey(e => e.TeamId).HasName("team_id");
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100).HasColumnName("name");
        builder.Property(e=>e.DepartmentId).IsRequired().HasColumnName("department_id");
        builder.Property(e=>e.TeamLead).IsRequired(false).HasColumnName("team_lead");
        builder.Property(e=>e.Status).IsRequired().HasColumnName("status").HasDefaultValue(TeamStatusEnum.Active);
        
        builder.HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(e => e.TeamLeadEmployee)
            .WithMany()
            .HasForeignKey(e=>e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}