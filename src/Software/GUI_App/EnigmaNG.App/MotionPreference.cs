namespace ThePinkMile.Enigmatic;

/// <summary>
/// App-wide motion preference (Settings → Display). When <see cref="ReducedMotion"/> is true,
/// decorative animations — currently the Live Model signal-path pulse — are suppressed and the
/// end state is shown directly. Wired from <c>SettingsViewModel.ReduceMotion</c>.
/// </summary>
public static class MotionPreference
{
    public static bool ReducedMotion { get; set; }
}