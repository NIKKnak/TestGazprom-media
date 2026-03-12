using Microsoft.EntityFrameworkCore;
using TestGazprom_media.Domain;

namespace TestGazprom_media.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var task = modelBuilder.Entity<TaskItem>();

        task.ToTable("Tasks");
        task.HasKey(t => t.Id);

        task.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(100);

        task.Property(t => t.Description)
            .HasMaxLength(400);

        task.Property(t => t.Status)
            .IsRequired()
            .HasConversion<int>();

        task.Property(t => t.Priority)
            .IsRequired()
            .HasDefaultValue(0);

        task.Property(t => t.CreatedAt)
            .IsRequired();

        task.Property(t => t.UpdatedAt)
            .IsRequired();
    }
}

