using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TheGathering.Domain.Entities;

namespace TheGathering.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Event>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.Location).HasMaxLength(500);
            e.Property(x => x.OwnerId).IsRequired();
            e.HasMany(x => x.Attendees)
             .WithOne(a => a.Event!)
             .HasForeignKey(a => a.EventId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Attendance>(a =>
        {
            a.HasKey(x => x.Id);
            a.HasIndex(x => new { x.EventId, x.UserId }).IsUnique();
        });
    }
}
