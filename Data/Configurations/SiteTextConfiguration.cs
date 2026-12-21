using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartupLab.Models.Entities;
using StartupLab.Services.Landing;

namespace StartupLab.Data.Configurations;

public class SiteTextConfiguration : IEntityTypeConfiguration<SiteText>
{
    public void Configure(EntityTypeBuilder<SiteText> builder)
    {
        builder.ToTable("site_text");

        builder.HasKey(t => t.Key);
        builder.Property(t => t.Key).HasColumnName("text_key").HasMaxLength(64);
        builder.Property(t => t.Value).IsRequired();

        // The home page texts from the Figma design. Admins will edit them later.
        builder.HasData(
            Text(LandingTextKeys.HeroImage, "/images/landing/hero-bangkok.jpg"),
            Text(LandingTextKeys.HeroTitle, "From University\nto Unicorn"),
            Text(LandingTextKeys.HeroText, "Startup.Lab is the Harbour.Space@UTCC incubation program. We help students and alumni turn ideas into real products, with mentors, office hours and a founders toolkit built in."),
            Text(LandingTextKeys.HeroPrimaryButton, "Join the program"),
            Text(LandingTextKeys.HeroSecondaryButton, "Explore startups"),
            Text(LandingTextKeys.HeroSignIn, "Sign in / Join"),
            Text(LandingTextKeys.QuickStartupsTitle, "Startups"),
            Text(LandingTextKeys.QuickStartupsText, "Portfolio & decks"),
            Text(LandingTextKeys.QuickOfficeHoursTitle, "Office Hours"),
            Text(LandingTextKeys.QuickOfficeHoursText, "Book a mentor"),
            Text(LandingTextKeys.QuickToolkitTitle, "Founders Toolkit"),
            Text(LandingTextKeys.QuickToolkitText, "Guides & glossary"),
            Text(LandingTextKeys.QuickUpdatesTitle, "Updates"),
            Text(LandingTextKeys.QuickUpdatesText, "News & feed"),
            Text(LandingTextKeys.AboutImage, "/images/landing/campus.jpg"),
            Text(LandingTextKeys.AboutLabel, "About Startup.Lab"),
            Text(LandingTextKeys.AboutTitle, "Where education, innovation and industry shape the future together."),
            Text(LandingTextKeys.AboutText, "Startup.Lab is the incubation program of Harbour.Space@UTCC. We help students and alumni turn innovative ideas into real products with global potential: building IP, validating with customers and preparing for international stages."),
            Text(LandingTextKeys.AboutPills, "Functional prototypes\nIntellectual property\nCustomer validation\nGlobal competitions\nCommercialization"),
            Text(LandingTextKeys.AboutLink, "Read about the program"),
            Text(LandingTextKeys.ResidencyLabel, "Residency & Journey · 1st Cohort"),
            Text(LandingTextKeys.ResidencyTitle, "Your path into the residency"),
            Text(LandingTextKeys.ResidencyLink, "Founder pathways"),
            Text(LandingTextKeys.StartupsLabel, "Portfolio"),
            Text(LandingTextKeys.StartupsTitle, "Highlighted startups"),
            Text(LandingTextKeys.StartupsLink, "More about startups"),
            Text(LandingTextKeys.ApplyTitle, "Your startup could be next"),
            Text(LandingTextKeys.ApplyText, "Open to HS@UTCC students and alumni, solo or in teams of up to 5."),
            Text(LandingTextKeys.ApplyButton, "Apply to Startup.Lab"),
            Text(LandingTextKeys.AboutUsLabel, "Who we are"),
            Text(LandingTextKeys.AboutUsLink, "More about us"),
            Text(LandingTextKeys.FooterText, "Startup.Lab Incubation Portal\ncampus.bangkok@harbour.space"),
            Text(LandingTextKeys.FooterCopyright, "© 2026 Harbour.Space@UTCC · Startup.Lab"));
    }

    private static SiteText Text(string key, string value) => new() { Key = key, Value = value };
}
