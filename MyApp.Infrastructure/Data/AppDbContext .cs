using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;

namespace MyApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
{
            public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>()
        .HasMany(u => u.Tasks)
        .WithOne(t => t.AssignedTo)
        .HasForeignKey(t => t.AssignedToUserId)
        .OnDelete(DeleteBehavior.Restrict); // ✅ FIX

    modelBuilder.Entity<TimeEntry>()
        .HasOne(te => te.User)
        .WithMany()
        .HasForeignKey(te => te.UserId)
        .OnDelete(DeleteBehavior.Restrict); // ✅ FIX

    modelBuilder.Entity<TimeEntry>()
        .HasOne(te => te.TaskItem)
        .WithMany()
        .HasForeignKey(te => te.TaskItemId)
        .OnDelete(DeleteBehavior.Cascade); // ✅ OK
}

}
}