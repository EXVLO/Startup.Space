using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartupLab.Models.Entities;

namespace StartupLab.Data.Configurations;

public class StartupConfiguration : IEntityTypeConfiguration<Startup>
{
    public void Configure(EntityTypeBuilder<Startup> builder)
    {
        builder.ToTable("startup");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("startup_id");

        builder.Property(s => s.Name).IsRequired();
        builder.Property(s => s.StatusLabel).HasMaxLength(40);
        builder.Property(s => s.CreatorId).HasColumnName("creator_id");

        // Deleting the creator's account keeps the startup; an admin can then give the creator role to someone else.
        builder.HasOne(s => s.Creator)
            .WithMany()
            .HasForeignKey(s => s.CreatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
