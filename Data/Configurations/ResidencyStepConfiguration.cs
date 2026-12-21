using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartupLab.Models.Entities;

namespace StartupLab.Data.Configurations;

public class ResidencyStepConfiguration : IEntityTypeConfiguration<ResidencyStep>
{
    public void Configure(EntityTypeBuilder<ResidencyStep> builder)
    {
        builder.ToTable("residency_step");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("residency_step_id");

        builder.Property(s => s.DateLabel).IsRequired().HasMaxLength(40);
        builder.Property(s => s.Title).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);

        // The first cohort's steps from the Figma design.
        builder.HasData(
            new ResidencyStep { Id = 1, DisplayOrder = 1, DateLabel = "Nov 17 – Dec 7", Title = "Apply", Description = "Share your idea, team and roadmap through the portal." },
            new ResidencyStep { Id = 2, DisplayOrder = 2, DateLabel = "Dec 8 – 12", Title = "Screening", Description = "Shortlisted teams interview with the Startup.Lab crew." },
            new ResidencyStep { Id = 3, DisplayOrder = 3, DateLabel = "Dec 16", Title = "Announcement", Description = "The first cohort of incubatees is announced." },
            new ResidencyStep { Id = 4, DisplayOrder = 4, DateLabel = "Jan 19", Title = "Kickoff", Description = "Mentors, office hours and the toolkit unlock." });
    }
}
