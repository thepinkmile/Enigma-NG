using System.Diagnostics;
using System.Net.Sockets;

namespace ThePinkMile.Enigmatic;

/// <summary>
/// Shared head plumbing (TASK_LOG\PER_OS_BUILD_PLAN.md): lives in the EnigmaNG.App core so
/// every platform head (EnigmaNG.Desktop / .Linux / .Mac) launches the stand-in API the
/// same way. Platform-agnostic — pure <see cref="Process"/> plumbing, no platform APIs.
/// Starts the stand-in hardware REST API (EnigmaNG.HardwareApi) as a headless background
/// child process on app launch so the dashboard has a live data source out of the box
/// (owner feedback, 2026-12-30). Robustness rules:
/// <list type="bullet">
/// <item>If something already serves the configured port, nothing is started (no
/// double-start).</item>
/// <item>Any launcher failure — missing API binary, no <c>dotnet</c> host, port
/// conflict, child crash — is swallowed: the app starts anyway and the shell degrades
/// to No-Hardware (educational) mode as it already does for an unreachable API.</item>
/// <item>The child is stopped when the app exits (normal shutdown, and a
/// <see cref="AppDomain.ProcessExit"/> backstop for early-exit paths).</item>
/// </list>
/// </summary>
public static class HardwareApiLauncher
{
    private const string DefaultApiUrl = "http://127.0.0.1:5219";
    private const string ApiAssemblyName = "EnigmaNG.HardwareApi";

    /// <summary>How long to wait for the child API to answer /health before giving up
    /// on readiness (the app continues regardless).</summary>
    private static readonly TimeSpan ReadinessTimeout = TimeSpan.FromSeconds(6);

    private static Process? _child;

    /// <summary>Attempts to launch the background API. Returns a disposable that stops
    /// the child, or <see langword="null"/> when nothing was started. Never throws.</summary>
    public static IDisposable? TryLaunch()
    {
        try
        {
            var apiUrl = ResolveApiUrl();
            if (!TryGetLocalEndpoint(apiUrl, out var host, out var port))
            {
                // Explicit non-loopback API (remote kiosk backend): no local child to spawn.
                return null;
            }

            if (IsPortInUse(host, port))
            {
                // Already running on the port — never double-start.
                return null;
            }

            if (!ResolveApiExecutable(out var startFileName, out var startArguments, out var workingDirectory))
            {
                return null;
            }

            var process = StartProcess(startFileName, startArguments, workingDirectory, apiUrl);
            if (process is null)
            {
                return null;
            }

            _child = process;
            AppDomain.CurrentDomain.ProcessExit += (_, _) => Stop();

            // Best-effort readiness wait so the shell's first hardware probe finds the
            // API up; a slow/dead child must never block startup for long.
            WaitForHealth(process, host, port, ReadinessTimeout);
            return new Lease();
        }
        catch
        {
            // Launcher failure must never crash the app.
            return null;
        }
    }

    /// <summary>Stops the background child if this process started it. Idempotent.</summary>
    public static void Stop()
    {
        var process = Interlocked.Exchange(ref _child, null);
        if (process is null)
        {
            return;
        }

        try
        {
            if (!process.HasExited && !process.WaitForExit(2000))
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch
        {
            // Teardown failure is not worth crashing the app over.
        }
    }

    private static string ResolveApiUrl()
    {
        var url = Environment.GetEnvironmentVariable("ENIGMANG_HARDWARE_API_URL");
        return string.IsNullOrWhiteSpace(url) ? DefaultApiUrl : url.Trim();
    }

    /// <summary>True when the URL points at this machine (loopback); remote URLs get no child.</summary>
    private static bool TryGetLocalEndpoint(string apiUrl, out string host, out int port)
    {
        host = "127.0.0.1";
        port = 5219;
        if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var uri))
        {
            return false;
        }

        var uriHost = uri.Host;
        var isLoopback = uriHost is "localhost" or "127.0.0.1" or "::1" ||
                         uriHost.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase);
        if (!isLoopback)
        {
            return false;
        }

        host = uriHost;
        port = uri.Port > 0 ? uri.Port : 5219;
        return true;
    }

    private static bool IsPortInUse(string host, int port)
    {
        try
        {
            using var probe = new TcpClient();
            var connect = probe.BeginConnect(host, port, null, null);
            if (connect.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(400)))
            {
                try
                {
                    probe.EndConnect(connect);
                }
                catch (SocketException)
                {
                    return false;
                }

                return true;
            }

            return false;
        }
        catch (SocketException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private readonly record struct ApiStart(string FileName, string Arguments, string WorkingDirectory);

    /// <summary>
    /// Finds the API to launch: (1) <c>ENIGMANG_HARDWARE_API_EXE</c> override,
    /// (2) the API apphost/dll beside this app (published layout), (3) a dev-tree walk-up
    /// to <c>EnigmaNG.HardwareApi/bin/**</c> launched via the <c>dotnet</c> host.
    /// </summary>
    private static bool ResolveApiExecutable(out string fileName, out string arguments, out string workingDirectory)
    {
        fileName = string.Empty;
        arguments = string.Empty;
        workingDirectory = AppContext.BaseDirectory;

        var exeOverride = Environment.GetEnvironmentVariable("ENIGMANG_HARDWARE_API_EXE");
        if (!string.IsNullOrWhiteSpace(exeOverride) && File.Exists(exeOverride))
        {
            fileName = exeOverride;
            workingDirectory = Path.GetDirectoryName(Path.GetFullPath(exeOverride)) ?? workingDirectory;
            return true;
        }

        var baseDir = AppContext.BaseDirectory;
        var exeName = OperatingSystem.IsWindows() ? $"{ApiAssemblyName}.exe" : ApiAssemblyName;
        var besideAppExe = Path.Combine(baseDir, exeName);
        if (File.Exists(besideAppExe))
        {
            fileName = besideAppExe;
            return true;
        }

        var besideAppDll = Path.Combine(baseDir, $"{ApiAssemblyName}.dll");
        if (File.Exists(besideAppDll) && TryFindDotnetHost(out var dotnet))
        {
            fileName = dotnet;
            arguments = $"\"{besideAppDll}\"";
            workingDirectory = baseDir;
            return true;
        }

        // Dev layout (dotnet run --project EnigmaNG.Desktop): walk up looking for the
        // API's build output; prefer the most recently built configuration.
        var dir = new DirectoryInfo(baseDir);
        for (var depth = 0; dir is not null && depth < 8; depth++, dir = dir.Parent)
        {
            var apiBin = Path.Combine(dir.FullName, ApiAssemblyName, "bin");
            if (!Directory.Exists(apiBin))
            {
                continue;
            }

            var candidate = Directory.EnumerateFiles(apiBin, $"{ApiAssemblyName}.dll", SearchOption.AllDirectories)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();
            if (candidate is not null && TryFindDotnetHost(out dotnet))
            {
                fileName = dotnet;
                arguments = $"\"{candidate}\"";
                workingDirectory = Path.GetDirectoryName(candidate) ?? workingDirectory;
                return true;
            }

            var exeCandidate = Directory.EnumerateFiles(apiBin, $"{ApiAssemblyName}.exe", SearchOption.AllDirectories)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();
            if (exeCandidate is not null && OperatingSystem.IsWindows())
            {
                fileName = exeCandidate;
                workingDirectory = Path.GetDirectoryName(exeCandidate) ?? workingDirectory;
                return true;
            }
        }

        return false;
    }

    private static bool TryFindDotnetHost(out string path)
    {
        path = OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet";
        return true; // Resolve on PATH at launch; a failure surfaces as a caught exception.
    }

    private static Process? StartProcess(string fileName, string arguments, string workingDirectory, string apiUrl)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        // Bind the child to the same URL the shell probes (EnigmaNg:Url ← env override).
        psi.Environment["EnigmaNg__Url"] = apiUrl;
        psi.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";

        var process = Process.Start(psi);
        if (process is null)
        {
            return null;
        }

        // Drain the pipes so a chatty child can never block on a full buffer; output is
        // diagnostics-only.
        process.OutputDataReceived += (_, e) => { if (e.Data is not null) Debug.WriteLine($"[HardwareApi] {e.Data}"); };
        process.ErrorDataReceived += (_, e) => { if (e.Data is not null) Debug.WriteLine($"[HardwareApi] {e.Data}"); };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    private static void WaitForHealth(Process process, string host, int port, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(700) };
        while (DateTime.UtcNow < deadline)
        {
            if (process.HasExited)
            {
                return;
            }

            try
            {
                using var response = http.GetAsync($"http://{host}:{port}/health").GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
            {
                // Not up yet — keep polling.
            }

            Thread.Sleep(250);
        }
    }

    private sealed class Lease : IDisposable
    {
        public void Dispose() => Stop();
    }
}