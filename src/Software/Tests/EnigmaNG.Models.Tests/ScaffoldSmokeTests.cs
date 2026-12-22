namespace EnigmaNG.Models.Tests;

/// <summary>
/// Scaffold smoke test proving the solution, test runner (xunit.v3 + MTP) and
/// project references build and run. Replaced by real model-layer tests in M1.
/// </summary>
public class ScaffoldSmokeTests
{
    [Fact]
    public void Model_Assembly_Is_Referenced()
    {
        // The Models project must be referenceable from the test assembly.
        var assembly = typeof(EnigmaNG.Models.Marker).Assembly;
        Assert.Equal("EnigmaNG.Models", assembly.GetName().Name);
    }
}