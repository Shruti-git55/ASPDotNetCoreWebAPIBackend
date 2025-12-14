using ASPDotNetCoreWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPDotNetCoreWebAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<ItemLabel> ItemLabels => Set<ItemLabel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItemLabel>().HasKey(il => new { il.ItemId, il.LabelId });

        modelBuilder.Entity<ItemLabel>()
            .HasOne(il => il.Item)
            .WithMany(i => i.ItemLabels)
            .HasForeignKey(il => il.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemLabel>()
            .HasOne(il => il.Label)
            .WithMany(l => l.ItemLabels)
            .HasForeignKey(il => il.LabelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sample data
        modelBuilder.Entity<Item>().HasData(
            new Item { Id = 1, Subject = "Welcome to the demo", Description = "This is a sample item.", Date = new DateTime(2025, 12, 14) },
            new Item { Id = 2, Subject = "Angular & .NET", Description = "Build modern apps fast.", Date = new DateTime(2025, 12, 14) },
            new Item { Id = 3, Subject = "Interview preparation", Description = "Be concise & clear.", Date = new DateTime(2025, 12, 14) }
        );

        modelBuilder.Entity<Label>().HasData(
            new Label { Id = 1, Name = "Important", Color = "#D93025", Description = "Tasks that need immediate attention." },
            new Label { Id = 2, Name = "Work", Color = "#1A73E8", Description = "Work related tasks and items." },
            new Label { Id = 3, Name = "Personal", Color = "#188038", Description = "Personal tasks and reminders." }
        );
    }
}
