using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartupLab.Models.Entities;

namespace StartupLab.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("booking");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("booking_id");

        builder.Property(b => b.UserId).HasColumnName("user_id");
        builder.Property(b => b.MentorId).HasColumnName("mentor_id");

        builder.Property(b => b.Topic).IsRequired().HasMaxLength(200);
        builder.Property(b => b.Description).HasMaxLength(2000);
        builder.Property(b => b.MeetingPlace).HasMaxLength(500);
        builder.Property(b => b.DeclineReason).HasMaxLength(500);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Mentor)
            .WithMany()
            .HasForeignKey(b => b.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new { b.MentorId, b.Status, b.StartAt });
        builder.HasIndex(b => new { b.UserId, b.Status, b.StartAt });
    }
}
