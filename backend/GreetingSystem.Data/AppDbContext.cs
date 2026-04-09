using GreetingSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GreetingSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Occasion> Occasions { get; set; }
    public DbSet<MessageTemplate> MessageTemplates { get; set; }
    public DbSet<WhatsAppConfig> WhatsAppConfigs { get; set; }
    public DbSet<ScheduledJob> ScheduledJobs { get; set; }
    public DbSet<MessageLog> MessageLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Employee - Occasion relationship
        modelBuilder.Entity<Occasion>()
            .HasOne(o => o.Employee)
            .WithMany(e => e.Occasions)
            .HasForeignKey(o => o.EmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Occasion - ScheduledJob relationship
        modelBuilder.Entity<ScheduledJob>()
            .HasOne(s => s.Occasion)
            .WithMany(o => o.ScheduledJobs)
            .HasForeignKey(s => s.OccasionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Occasion - MessageLog relationship
        modelBuilder.Entity<MessageLog>()
            .HasOne(m => m.Occasion)
            .WithMany(o => o.MessageLogs)
            .HasForeignKey(m => m.OccasionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
