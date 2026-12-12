using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartupLab.Models.Entities;

namespace StartupLab.Data.Configurations;

public class SitePageConfiguration : IEntityTypeConfiguration<SitePage>
{
    public void Configure(EntityTypeBuilder<SitePage> builder)
    {
        builder.ToTable("site_page");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("site_page_id");

        builder.Property(p => p.Slug).IsRequired().HasMaxLength(32);
        builder.HasIndex(p => p.Slug).IsUnique();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Content).IsRequired();

        builder.HasData(
            new SitePage { Id = 1, Slug = "privacy", Title = "Privacy Policy", Content = "" },
            new SitePage { Id = 2, Slug = "faq", Title = "FAQ", Content = "" },
            new SitePage
            {
                Id = 3,
                Slug = "about",
                Title = "About Us",
                Content = "Startup.Lab is where students show the startups they are building. Founders publish their startups, learn with the Founders Toolkit, follow the news, and get advice from our mentors."
            });
    }
}
