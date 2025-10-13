using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Incident> Incidents => Set<Incident>(); //arsid - Creating a table for Incident entities and lets EF Core access it
    
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Incident>(e =>
        {
            // Reporter (required) FK → Users(Id)
            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(i => i.ReporterUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Handler (optional) FK → Users(Id)
            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(i => i.HandlerUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Constraints / indexes
            e.Property(i => i.Severity).HasMaxLength(50).IsRequired();
            e.Property(i => i.Status).HasMaxLength(50).IsRequired();
            e.Property(i => i.CVE).HasMaxLength(50);
            e.Property(i => i.SystemName).HasMaxLength(100);

            e.HasIndex(i => i.CreatedAt);
            e.HasIndex(i => new { i.Status, i.Severity });
        });

        base.OnModelCreating(b);
    }

}
