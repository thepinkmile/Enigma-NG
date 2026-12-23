using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ThePinkMile.Enigmatic.HardwareContracts;
using Xunit;

namespace ThePinkMile.Enigmatic.Integration.Tests;

/// <summary>
/// Direct (non-Reqnroll) tests for the configuration-apply endpoint, component
/// identification and the simulated failure profiles. Each test gets its own isolated
/// in-memory host so stored configuration and simulated profile never leak between tests.
/// </summary>
public sealed class HardwareApiSimulationTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    /// <summary>Classic 3-rotor Enigma I pipeline (same shape as the Reqnroll steps use).</summary>
    private const string ThreeRotorConfiguration = """
    {
      "Id": "enigma-i-apply-test",
      "Name": "Enigma I (apply test)",
      "Description": "Classic 3-rotor pipeline with plugboard and UKW-B reflector.",
      "SourceVariantId": "enigma-alpha26-historical",
      "Stages": [
        { "Kind": "Keyboard" },
        { "Kind": "Plugboard", "PlugboardPairs": [[1, 2]] },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "III", "RingSetting": 0, "Position": 0 },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "II", "RingSetting": 0, "Position": 0 },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "I", "RingSetting": 0, "Position": 0 },
        { "Kind": "Reflector", "ReflectorVariantId": "enigma-alpha26-historical", "ReflectorWiringId": "UKW-B" },
        { "Kind": "Lampboard" }
      ]
    }
    """;

    public HardwareApiSimulationTests()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private Task<HttpResponseMessage> ApplyAsync(string configurationJson, string? profile = null)
    {
        var path = profile is null
            ? "/api/configuration/apply"
            : $"/api/configuration/apply?profile={Uri.EscapeDataString(profile)}";
        return _client.PostAsync(path, new StringContent(configurationJson, System.Text.Encoding.UTF8, "application/json"));
    }

    private async Task<JsonDocument> GetJsonAsync(string path)
    {
        var response = await _client.GetAsync(path);
        response.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ApplyStoresAndReturnsTheStoredConfiguration()
    {
        var response = await ApplyAsync(ThreeRotorConfiguration);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var applied = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("enigma-i-apply-test", applied.RootElement.GetProperty("id").GetString());
        Assert.Equal("Enigma I (apply test)", applied.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public async Task GetConfigurationReflectsTheAppliedConfiguration()
    {
        var apply = await ApplyAsync(ThreeRotorConfiguration);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var stored = await GetJsonAsync("/api/configuration");
        Assert.Equal("enigma-i-apply-test", stored.RootElement.GetProperty("id").GetString());
        var stages = stored.RootElement.GetProperty("stages").EnumerateArray().ToList();
        Assert.Equal(7, stages.Count);
        Assert.Equal("Rotor", stages[2].GetProperty("kind").GetString());
    }

    [Fact]
    public async Task ApplyRejectsAnInvalidConfiguration()
    {
        var response = await ApplyAsync("{ this is not json");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        // A rejected apply must not have stored anything.
        var get = await _client.GetAsync("/api/configuration");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task DefaultProfileIdentifiesTheExpectedComponents()
    {
        using var body = await GetJsonAsync("/api/hardware/identify");
        var components = body.RootElement.EnumerateArray().ToList();

        Assert.Equal(8, components.Count);
        Assert.All(components, c => Assert.True(c.GetProperty("present").GetBoolean()));

        var ids = components.Select(c => c.GetProperty("componentId").GetString()).ToList();
        Assert.Contains("controller-board", ids);
        Assert.Contains("power-module", ids);
        Assert.Contains("rotor-mini-stack", ids);
        Assert.Contains("reflector-cartridge", ids);
        Assert.Contains("cypher-input-board", ids);
        Assert.Contains("cypher-output-board", ids);
        Assert.Contains("plugboard-board", ids);
        Assert.Contains("encoder-module", ids);

        var stack = components.First(c => c.GetProperty("componentId").GetString() == "rotor-mini-stack");
        Assert.Equal("ENIG-CYP-3ROTOR", stack.GetProperty("variant").GetString());
    }

    [Fact]
    public async Task DefaultProfileHasNoFaults()
    {
        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.True(body.RootElement.GetProperty("isHealthy").GetBoolean());
        Assert.Empty(body.RootElement.GetProperty("faults").EnumerateArray());
        Assert.Equal(HardwareSimulationProfiles.FullyCompatible,
            body.RootElement.GetProperty("activeProfile").GetString());
    }

    [Fact]
    public async Task DefaultProfileWithAppliedConfigurationHasNoFaults()
    {
        var apply = await ApplyAsync(ThreeRotorConfiguration);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.True(body.RootElement.GetProperty("isHealthy").GetBoolean());
        Assert.Empty(body.RootElement.GetProperty("faults").EnumerateArray());
    }

    [Fact]
    public async Task IncompatibleReflectorVariantProducesAFault()
    {
        var apply = await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.IncompatibleReflector);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.False(body.RootElement.GetProperty("isHealthy").GetBoolean());

        var faults = body.RootElement.GetProperty("faults").EnumerateArray().ToList();
        var fault = Assert.Single(faults);
        Assert.Equal("reflector-cartridge", fault.GetProperty("componentId").GetString());
        Assert.Equal("INCOMPATIBLE_VARIANT", fault.GetProperty("code").GetString());
        Assert.Equal("error", fault.GetProperty("severity").GetString());
        Assert.Contains("UKW-B", fault.GetProperty("message").GetString());
    }

    [Fact]
    public async Task MissingPlugboardBoardProducesAFaultOnlyWhenTheConfigurationNeedsIt()
    {
        // No stored configuration: the missing board alone raises no configuration fault.
        using (var before = await GetJsonAsync("/api/hardware/health"))
        {
            Assert.Empty(before.RootElement.GetProperty("faults").EnumerateArray());
        }

        var apply = await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.MissingPlugboardBoard);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.False(body.RootElement.GetProperty("isHealthy").GetBoolean());
        var fault = Assert.Single(body.RootElement.GetProperty("faults").EnumerateArray().ToList());
        Assert.Equal("plugboard-board", fault.GetProperty("componentId").GetString());
        Assert.Equal("COMPONENT_MISSING", fault.GetProperty("code").GetString());

        // Identification reflects the missing board.
        using var identify = await GetJsonAsync("/api/hardware/identify");
        var plugboard = identify.RootElement.EnumerateArray()
            .First(c => c.GetProperty("componentId").GetString() == "plugboard-board");
        Assert.False(plugboard.GetProperty("present").GetBoolean());
    }

    [Fact]
    public async Task MissingRotorStackProducesAFaultForRotorConfigurations()
    {
        var apply = await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.MissingRotorStack);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.False(body.RootElement.GetProperty("isHealthy").GetBoolean());
        var fault = Assert.Single(body.RootElement.GetProperty("faults").EnumerateArray().ToList());
        Assert.Equal("rotor-mini-stack", fault.GetProperty("componentId").GetString());
        Assert.Equal("COMPONENT_MISSING", fault.GetProperty("code").GetString());
    }

    [Fact]
    public async Task IncompatibleRotorStackCapacityProducesAFault()
    {
        var apply = await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.IncompatibleRotorStack);
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.False(body.RootElement.GetProperty("isHealthy").GetBoolean());
        var fault = Assert.Single(body.RootElement.GetProperty("faults").EnumerateArray().ToList());
        Assert.Equal("rotor-mini-stack", fault.GetProperty("componentId").GetString());
        Assert.Equal("INCOMPATIBLE_VARIANT", fault.GetProperty("code").GetString());
        Assert.Contains("3 rotor", fault.GetProperty("message").GetString());
    }

    [Fact]
    public async Task UnknownSimulatedProfileIsRejected()
    {
        var response = await ApplyAsync(ThreeRotorConfiguration, "totally-bogus-profile");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        // Rejected apply must not have stored a configuration or switched the profile.
        var get = await _client.GetAsync("/api/configuration");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var health = await GetJsonAsync("/api/hardware/health");
        Assert.Equal(HardwareSimulationProfiles.FullyCompatible,
            health.RootElement.GetProperty("activeProfile").GetString());
    }

    [Fact]
    public async Task ApplyCanSwitchBackToTheFullyCompatibleProfile()
    {
        await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.MissingRotorStack);
        var switchBack = await ApplyAsync(ThreeRotorConfiguration, HardwareSimulationProfiles.FullyCompatible);
        Assert.Equal(HttpStatusCode.OK, switchBack.StatusCode);

        using var body = await GetJsonAsync("/api/hardware/health");
        Assert.True(body.RootElement.GetProperty("isHealthy").GetBoolean());
        Assert.Equal(HardwareSimulationProfiles.FullyCompatible,
            body.RootElement.GetProperty("activeProfile").GetString());
    }
}
