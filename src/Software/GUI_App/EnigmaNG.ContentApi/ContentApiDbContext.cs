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
    public DbSet<ContentReference> ContentReferences => Set<ContentReference>();
    public DbSet<ContentLink> ContentLinks => Set<ContentLink>();
    public DbSet<ContentImage> ContentImages => Set<ContentImage>();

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
        });

        // Citations are their own catalog table linked to any entity type
        // (owner decision 2026-12-31 — DEC-111), not an owned topic collection.
        modelBuilder.Entity<ContentReference>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => new { r.EntityType, r.EntityId, r.Ordinal }).IsUnique();
            e.HasIndex(r => new { r.EntityType, r.EntityId });
            e.HasIndex(r => r.ContentVersion);
            e.Property(r => r.Citation).IsRequired();
        });

        modelBuilder.Entity<ContentLink>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => new { l.SourceType, l.SourceId });
            e.HasIndex(l => new { l.TargetType, l.TargetId });
            e.HasIndex(l => new { l.SourceType, l.SourceId, l.TargetType, l.TargetId, l.Kind }).IsUnique();
            e.HasIndex(l => l.ContentVersion);
        });

        modelBuilder.Entity<ContentImage>(e =>
        {
            e.HasKey(i => i.Id);
            e.HasIndex(i => i.ContentVersion);
            e.Property(i => i.License).IsRequired();
        });
    }
}