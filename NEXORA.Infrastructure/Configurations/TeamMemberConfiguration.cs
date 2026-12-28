using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NEXORA.Domain.Entities;

namespace NEXORA.Infrastructure.Configurations;

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("team_members");

        builder.HasKey(e => e.Id).HasName("team_member_id");

        builder.Property(e => e.Id)
            .HasColumnName("team_member_id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.TeamId)
            .HasColumnName("team_id")
            .IsRequired();

        builder.Property(e => e.MemberId)
            .HasColumnName("member_id")
            .IsRequired();

        builder.HasIndex(e => e.MemberId)
            .IsUnique();

        builder.HasOne(e => e.Team)
            .WithMany()
            .HasForeignKey(e => e.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Employee)
            .WithOne()
            .HasForeignKey<TeamMember>(e => e.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}