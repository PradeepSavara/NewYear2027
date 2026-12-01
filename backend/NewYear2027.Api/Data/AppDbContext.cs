using Microsoft.EntityFrameworkCore;
using NewYear2027.Api.Models;

namespace NewYear2027.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Rsvp> Rsvps => Set<Rsvp>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var rsvp = modelBuilder.Entity<Rsvp>();
        rsvp.HasKey(item => item.Id);
        rsvp.Property(item => item.FullName).HasMaxLength(100).IsRequired();
        rsvp.Property(item => item.Email).HasMaxLength(254).IsRequired();
        rsvp.Property(item => item.NormalizedEmail).HasMaxLength(254).IsRequired();
        rsvp.Property(item => item.CreatedAtUtc).IsRequired();
        rsvp.HasIndex(item => item.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("UX_Rsvps_NormalizedEmail");
    }
}