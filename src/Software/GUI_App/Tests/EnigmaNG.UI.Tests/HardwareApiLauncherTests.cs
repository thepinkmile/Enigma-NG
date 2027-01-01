using System.Net;
using System.Net.Sockets;
using Xunit;
using Launcher = ThePinkMile.Enigmatic.HardwareApiLauncher;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Guard rails for the background HardwareApi child lifecycle (owner feedback E4 —
/// stray <c>.NET Host</c> processes locking EnigmaNG.HardwareApi.dll). These tests
/// only exercise the no-spawn paths, so they never launch a real process: the
/// kill-on-close job-object plumbing itself is validated by the OS at runtime.
/// </summary>
[Trait("Slice", "Shell")]
[Trait("Batch", "B1")]
public class HardwareApiLauncherTests : IDisposable
{
    private readonly string? _originalUrl =
        Environment.GetEnvironmentVariable("ENIGMANG_HARDWARE_API_URL");

    public void Dispose() =>
        Environment.SetEnvironmentVariable("ENIGMANG_HARDWARE_API_URL", _originalUrl);

    [Fact]
    public void TryLaunch_Never_Double_Starts_When_Port_Already_Serves()
    {
        // An orphaned API (or any server) on the port must never be started twice —
        // and the launcher must not spawn a second child behind it.
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            Environment.SetEnvironmentVariable(
                "ENIGMANG_HARDWARE_API_URL", $"http://127.0.0.1:{port}");

            Assert.Null(Launcher.TryLaunch());
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact]
    public void TryLaunch_Skips_Child_For_Remote_Api_Url()
    {
        // A remote kiosk backend has no local child to manage.
        Environment.SetEnvironmentVariable(
            "ENIGMANG_HARDWARE_API_URL", "http://kiosk.internal.example:5219");

        Assert.Null(Launcher.TryLaunch());
    }

    [Fact]
    public void Stop_Is_Idempotent_When_Nothing_Was_Launched()
    {
        // The shutdown backstop (ProcessExit / lease disposal) must be safe to call
        // any number of times, including when no child was ever started.
        Launcher.Stop();
        Launcher.Stop();
    }
}
