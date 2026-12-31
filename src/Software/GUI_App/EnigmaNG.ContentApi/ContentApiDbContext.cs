using Microsoft.EntityFrameworkCore;
using ThePinkMile.Enigmatic.ContentApi.Entities;

namespace ThePinkMile.Enigmatic.ContentApi;

/// <summary>
/// EF CoreDbContext for the content store (SQLite). Schema-only migrations;
/// content changes travel through the seed importer, never migrations
/// (see TASK_LOG\ADR_CONTENT_API.md §4).
/// </summary>
public sealed class ContentApiDbContext(DbContextOptions<ContentApiDbContext> options)
    : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<MachineLocation> Locations => Set<MachineLocation>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();
    public DbSet<MachineConfiguration> Configurations => Set<MachineConfiguration>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<TopicReference> TopicReferences => Set<TopicReference>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Profile>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => p.ContentVersion);
            e.Property(p => p.Name).IsRequired();
        });

        modelBuilder.Entity<MachineLocation>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => l.ContentVersion);
        });

        modelBuilder.Entity<TimelineEvent>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.ContentVersion);
            e.HasIndex(t => t.SortKey);
        });

        modelBuilder.Entity<MachineConfiguration>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.ContentVersion);
        });

        modelBuilder.Entity<Topic>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.ContentVersion);
            e.HasMany(t => t.References)
             .WithOne()
             .HasForeignKey(r => r.TopicId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TopicReference>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => new { r.TopicId, r.Ordinal }).IsUnique();
            e.Property(r => r.Citation).IsRequired();
        });
    }
}