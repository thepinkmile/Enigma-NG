using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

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
/// <item>On Windows the child is additionally assigned to a job object with
/// <c>JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE</c>, so the OS kills it even when the app
/// dies without running any managed cleanup (task-kill, crash, power loss). This
/// closes the orphan hole behind the stray <c>.NET Host</c> processes locking
/// <c>EnigmaNG.HardwareApi.dll</c> (owner feedback E4): without it a hard-killed app
/// left the child serving the port forever, and later launches saw the port in use
/// and skipped both start and cleanup.</item>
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

    /// <summary>Windows kill-on-close job holding the child (E4). Closed in
    /// <see cref="Stop"/>; if the app dies hard, the OS closes it and kills the job.</summary>
    private static IntPtr _childJob;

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
            AssignToKillJob(process);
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
        if (process is not null)
        {
            try
            {
                // Kill immediately (owner feedback E4): the child is created with
                // CreateNoWindow and redirected pipes, so it never receives a console
                // signal and would never exit on its own — the old polite wait only
                // delayed teardown by 2 s before the kill. Kill the whole tree so no
                // dotnet host survives holding EnigmaNG.HardwareApi.dll locks.
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }

                process.WaitForExit(2000);
            }
            catch
            {
                // Teardown failure is not worth crashing the app over; closing the
                // job handle below still kills the child on Windows.
            }
        }

        CloseChildJob();
    }

    /// <summary>Assigns the child to a Windows job object flagged
    /// <c>KILL_ON_JOB_CLOSE</c>. When the last handle to the job closes — including
    /// when the app process is terminated without running managed cleanup — the OS
    /// kills every process in the job, so a stray <c>.NET Host</c> can never outlive
    /// the app (E4 root-cause fix). Best-effort: any failure just falls back to the
    /// managed cleanup paths.</summary>
    private static void AssignToKillJob(Process process)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            var job = CreateJobObjectW(IntPtr.Zero, null);
            if (job == IntPtr.Zero)
            {
                return;
            }

            var info = new JOBOBJECT_BASIC_LIMIT_INFORMATION
            {
                LimitFlags = JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE,
            };

            if (!SetInformationJobObject(
                    job, JOB_OBJECT_BASIC_LIMIT_INFORMATION, ref info,
                    (uint)Marshal.SizeOf<JOBOBJECT_BASIC_LIMIT_INFORMATION>()) ||
                !AssignProcessToJobObject(job, process.Handle))
            {
                CloseJobHandle(job);
                return;
            }

            _childJob = job;
        }
        catch
        {
            // Job plumbing is a safety net; never fail the launch over it.
        }
    }

    private static void CloseChildJob()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var job = Interlocked.Exchange(ref _childJob, IntPtr.Zero);
        if (job != IntPtr.Zero)
        {
            CloseJobHandle(job);
        }
    }

    private const int JOB_OBJECT_BASIC_LIMIT_INFORMATION = 2;
    private const uint JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE = 0x2000;

    [StructLayout(LayoutKind.Sequential)]
    private struct JOBOBJECT_BASIC_LIMIT_INFORMATION
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }

    [SupportedOSPlatform("windows")]
    private static extern IntPtr CreateJobObjectW(IntPtr lpJobAttributes, string? lpName);

    [SupportedOSPlatform("windows")]
    private static extern bool SetInformationJobObject(
        IntPtr hJob, int jobObjectInformationClass,
        ref JOBOBJECT_BASIC_LIMIT_INFORMATION jobObjectInformation, uint jobObjectInformationLength);

    [SupportedOSPlatform("windows")]
    private static extern bool AssignProcessToJobObject(IntPtr hJob, IntPtr hProcess);

    [SupportedOSPlatform("windows")]
    private static extern bool CloseHandle(IntPtr hObject);

    [SupportedOSPlatform("windows")]
    private static void CloseJobHandle(IntPtr handle)
    {
        try
        {
            CloseHandle(handle);
        }
        catch
        {
            // Nothing useful to do if the handle is already invalid.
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