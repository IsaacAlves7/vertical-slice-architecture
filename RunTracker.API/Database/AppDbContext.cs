using Microsoft.EntityFrameworkCore;
using RunTracker.API.Database.Entities;

namespace RunTracker.API.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Workout> Workouts => Set<Workout>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Type).IsRequired().HasMaxLength(50);
            entity.Property(a => a.DistanceKm).IsRequired();
            entity.Property(a => a.Duration).IsRequired();
            entity.Property(a => a.Date).IsRequired();
            entity.HasOne(a => a.Workout)
                  .WithMany(w => w.Activities)
                  .HasForeignKey(a => a.WorkoutId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Workout>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Title).IsRequired().HasMaxLength(150);
        });
    }
}
