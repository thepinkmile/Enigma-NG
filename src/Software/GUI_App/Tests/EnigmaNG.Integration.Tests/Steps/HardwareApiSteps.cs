using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;
using Xunit;

namespace ThePinkMile.Enigmatic.Integration.Tests.Steps;

[Binding]
public sealed class HardwareApiSteps : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private HttpClient? _client;
    private HttpResponseMessage? _response;
    private JsonDocument? _body;

    /// <summary>Lazily created per scenario (Reqnroll does not drive xunit's IAsyncLifetime on v2).</summary>
    private HttpClient Client => _client ??= _factory.CreateClient();

    private static readonly string ValidConfiguration = """
    {
      "Id": "enigma-i-wehrmacht-test",
      "Name": "Enigma I (test)",
      "Description": "Classic 3-rotor pipeline used by the integration tests.",
      "SourceVariantId": "enigma-alpha26-historical",
      "Stages": [
        { "Kind": "Keyboard" },
        { "Kind": "Plugboard", "PlugboardPairs": [] },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "III", "RingSetting": 0, "Position": 0 },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "II", "RingSetting": 0, "Position": 0 },
        { "Kind": "Rotor", "RotorVariantId": "enigma-alpha26-historical", "RotorWiringId": "I", "RingSetting": 0, "Position": 0 },
        { "Kind": "Reflector", "ReflectorVariantId": "enigma-alpha26-historical", "ReflectorWiringId": "UKW-B" },
        { "Kind": "Lampboard" }
      ]
    }
    """;

    public HardwareApiSteps()
    {
        // One isolated in-memory host per scenario: configuration state never leaks
        // between scenarios, and no real port is bound.
        _factory = new WebApplicationFactory<Program>();
    }

    public void Dispose()
    {
        _response?.Dispose();
        _body?.Dispose();
        _client?.Dispose();
        _factory.Dispose();
    }

    [When(@"I GET (.*)")]
    public async Task WhenIGet(string path)
    {
        _response?.Dispose();
        _body?.Dispose();
        _response = await Client.GetAsync(path);
        var raw = await _response.Content.ReadAsStringAsync();
        if (_response.StatusCode == HttpStatusCode.OK && raw.Length > 0)
        {
            _body = JsonDocument.Parse(raw);
        }
    }

    [When(@"I PUT a valid Enigma machine configuration")]
    public Task WhenIPutValidConfiguration() => PutAsync(ValidConfiguration);

    [When(@"I PUT the text ""(.*)""")]
    public Task WhenIPutText(string text) => PutAsync(text);

    private async Task PutAsync(string body)
    {
        _response?.Dispose();
        _response = await Client.PutAsync("/api/configuration",
            new StringContent(body, System.Text.Encoding.UTF8, "application/json"));
    }

    [When(@"I POST (.*) for target ""(.*)""")]
    public async Task WhenIPostForTarget(string path, string target)
    {
        _response?.Dispose();
        _body?.Dispose();
        _response = await Client.PostAsJsonAsync(path, new { target });
        var raw = await _response.Content.ReadAsStringAsync();
        if (_response.StatusCode == HttpStatusCode.OK) _body = JsonDocument.Parse(raw);
    }

    [Then(@"the response status is (.*)")]
    public void ThenTheResponseStatusIs(int expected)
    {
        Assert.NotNull(_response);
        Assert.Equal((HttpStatusCode)expected, _response.StatusCode);
    }

    [Then(@"the body reports mode ""(.*)""")]
    public void ThenTheBodyReportsMode(string mode)
    {
        Assert.NotNull(_body);
        Assert.Equal(mode, _body!.RootElement.GetProperty("mode").GetString());
    }

    [Then(@"hardware is detected")]
    public void ThenHardwareIsDetected()
    {
        Assert.NotNull(_body);
        Assert.True(_body!.RootElement.GetProperty("hardwareDetected").GetBoolean());
    }

    [Then(@"the service is marked simulated")]
    public void ThenTheServiceIsMarkedSimulated()
    {
        Assert.NotNull(_body);
        Assert.True(_body!.RootElement.GetProperty("isSimulated").GetBoolean());
    }

    [Then(@"there are (.*) readings")]
    public void ThenThereAreReadings(int expected)
    {
        Assert.NotNull(_body);
        Assert.Equal(expected, _body!.RootElement.EnumerateArray().Count());
    }

    [Then(@"the (.*) sensor reports address ""(.*)""")]
    public void ThenTheSensorReportsAddress(string sensor, string address)
    {
        Assert.NotNull(_body);
        var sensorId = $"ina219-{sensor.Replace(' ', '-')}";
        var reading = _body!.RootElement.EnumerateArray()
            .First(r => r.GetProperty("sensorId").GetString() == sensorId);
        // NOTE: System.Text.Json's camelCase policy maps "I2cAddress" -> "i2CAddress"
        // (only the leading uppercase run is lowercased), hence the odd casing here.
        Assert.Equal(address, reading.GetProperty("i2CAddress").GetString());
    }

    [Then(@"every rotor stack current is within (.*) to (.*) amps")]
    public void ThenEveryRotorStackCurrentIsWithin(double min, double max)
    {
        Assert.NotNull(_body);
        foreach (var reading in _body!.RootElement.EnumerateArray())
        {
            if (reading.GetProperty("sensorId").GetString() != "ina219-rotor-stack") continue;
            var current = reading.GetProperty("currentAmps").GetDouble();
            Assert.InRange(current, min, max);
        }
    }

    [Then(@"the stored configuration names the classic Enigma I pipeline")]
    public void ThenTheStoredConfigurationNamesTheClassicPipeline()
    {
        Assert.NotNull(_body);
        Assert.Equal("enigma-i-wehrmacht-test", _body!.RootElement.GetProperty("id").GetString());
        var stages = _body.RootElement.GetProperty("stages").EnumerateArray().ToList();
        Assert.Equal(7, stages.Count);
        Assert.Equal("Keyboard", stages[0].GetProperty("kind").GetString());
        Assert.Equal("Lampboard", stages[^1].GetProperty("kind").GetString());
    }

    [Then(@"no configuration is stored")]
    public void ThenNoConfigurationIsStored()
    {
        // The rejected PUT must not have stored anything: a GET on the same host 404s.
        var response = Client.GetAsync("/api/configuration").GetAwaiter().GetResult();
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then(@"programming is not active")]
    public void ThenProgrammingIsNotActive()
    {
        Assert.NotNull(_body);
        Assert.False(_body!.RootElement.GetProperty("isProgramming").GetBoolean());
    }

    [Then(@"programming is reported unsupported")]
    public void ThenProgrammingIsReportedUnsupported()
    {
        Assert.NotNull(_body);
        Assert.False(_body!.RootElement.GetProperty("isProgramming").GetBoolean());
        Assert.Equal(0, _body.RootElement.GetProperty("progressPercent").GetDouble());
    }

    private JsonElement SystemStats => _body!.RootElement;

    [Then(@"the feed has at least (.*) entries")]
    public void ThenTheFeedHasAtLeastEntries(int count)
    {
        Assert.NotNull(_body);
        Assert.True(_body!.RootElement.EnumerateArray().Count() >= count);
    }

    [Then(@"every entry has a timestamp and a message")]
    public void ThenEveryEntryHasATimestampAndAMessage()
    {
        Assert.NotNull(_body);
        foreach (var element in _body!.RootElement.EnumerateArray())
        {
            Assert.True(element.TryGetProperty("timestampUtc", out _));
            Assert.False(string.IsNullOrWhiteSpace(element.GetProperty("message").GetString()));
        }
    }

    [Then(@"the CPLD is online")]
    public void ThenTheCpldIsOnline()
    {
        Assert.True(SystemStats.GetProperty("cpldOnline").GetBoolean());
    }

    [Then(@"the encoded message count is non-negative")]
    public void ThenTheEncodedMessageCountIsNonNegative()
    {
        Assert.True(SystemStats.GetProperty("messagesEncoded").GetInt64() >= 0);
    }

    [Then(@"the last encode latency is between (.*) and (.*) milliseconds")]
    public void ThenTheLastEncodeLatencyIsBetween(double min, double max)
    {
        Assert.InRange(SystemStats.GetProperty("lastEncodeLatencyMs").GetDouble(), min, max);
    }

    [Then(@"the CPU temperature is between (.*) and (.*) degrees")]
    public void ThenTheCpuTemperatureIsBetween(double min, double max)
    {
        Assert.InRange(SystemStats.GetProperty("cpuTempC").GetDouble(), min, max);
    }

    [Then(@"the eFuse temperature is between (.*) and (.*) degrees")]
    public void ThenTheEfuseTemperatureIsBetween(double min, double max)
    {
        Assert.InRange(SystemStats.GetProperty("efuseTempC").GetDouble(), min, max);
    }

    [Then(@"the CPU usage is between (.*) and (.*) percent")]
    public void ThenTheCpuUsageIsBetween(double min, double max)
    {
        Assert.InRange(SystemStats.GetProperty("cpuUsagePercent").GetDouble(), min, max);
    }

    [Then(@"the RAM usage is positive and below the total")]
    public void ThenTheRamUsageIsPositiveAndBelowTheTotal()
    {
        var used = SystemStats.GetProperty("ramUsedMb").GetDouble();
        var total = SystemStats.GetProperty("ramTotalMb").GetDouble();
        Assert.True(used > 0, "RAM usage should be positive.");
        Assert.True(used < total, "RAM usage should be below the total.");
    }
}