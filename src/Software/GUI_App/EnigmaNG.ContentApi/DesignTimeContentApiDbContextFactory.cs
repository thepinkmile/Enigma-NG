using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ThePinkMile.Enigmatic.ContentApi;

/// <summary>
/// Design-time context factory so <c>dotnet ef migrations add</c> can diff the model
/// without booting the REST host (the runtime host configures the same context from
/// appsettings / EnigmaNg:ContentDb). The connection string is never used for design-
/// time operations — the factory only supplies the model.
/// </summary>
public sealed class DesignTimeContentApiDbContextFactory
    : IDesignTimeDbContextFactory<ContentApiDbContext>
{
    public ContentApiDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ContentApiDbContext>()
            .UseSqlite("Data Source=contentapi-design-time.db")
            .Options;
        return new ContentApiDbContext(options);
    }
}