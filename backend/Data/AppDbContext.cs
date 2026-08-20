using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
 public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<WorkEntry> WorkEntries => Set<WorkEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        builder.Entity<Project>()
            .HasIndex(project => project.ProjectNumber)
            .IsUnique();

        builder.Entity<WorkEntry>()
            .HasIndex(entry => new
            {
                entry.UserId,
                entry.StartedAtUtc
            });

        builder.Entity<WorkEntry>()
            .Property(entry => entry.Latitude)
            .HasPrecision(9, 6);

        builder.Entity<WorkEntry>()
            .Property(entry => entry.Longitude)
            .HasPrecision(9, 6);

        builder.Entity<WorkEntry>()
            .HasOne(entry => entry.User)
            .WithMany(user => user.WorkEntries)
            .HasForeignKey(entry => entry.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkEntry>()
            .HasOne(entry => entry.Project)
            .WithMany()
            .HasForeignKey(entry => entry.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}