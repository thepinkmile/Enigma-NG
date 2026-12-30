using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Serialising collection for tests that flip the global static DemoTelemetry.Enabled flag
/// (Avery round-6 #5). Members of a DisableParallelization collection run one class at a
/// time, before any parallel collection, so the flag cannot race between test classes.
/// Every class that toggles DemoTelemetry.Enabled must carry [Collection(...)] below.
/// </summary>
[CollectionDefinition(DemoTelemetryCollection.Name, DisableParallelization = true)]
public sealed class DemoTelemetryCollection
{
    public const string Name = "DemoTelemetry";
}