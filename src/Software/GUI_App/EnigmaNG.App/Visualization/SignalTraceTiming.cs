namespace ThePinkMile.Enigmatic.Visualization;

/// <summary>
/// Pure timing model for the single-pass signal trace: the pulse advances along the route
/// exactly once per stroke (0 → 1), holds briefly at the lamp, then rests (route hidden)
/// until the next stroke — it never loops and never replays from the key.
/// </summary>
public static class SignalTraceTiming
{
    /// <summary>Default full stroke cycle (key press → lamp → hold) in seconds at 1× speed.</summary>
    public const float DefaultCycleSeconds = 1.8f;

    /// <summary>Key press and rotor step occupy the first slice of the cycle.</summary>
    public static float StepSeconds(float cycleSeconds) => MathF.Min(0.35f, cycleSeconds * 0.25f);

    /// <summary>Moment the pulse reaches the lamp.</summary>
    public static float ArrivalSeconds(float cycleSeconds) => cycleSeconds - StepSeconds(cycleSeconds);

    /// <summary>How long the completed route stays lit at the lamp before the trace rests.</summary>
    public static float HoldSeconds(float cycleSeconds) =>
        MathF.Max(0.6f, (ArrivalSeconds(cycleSeconds) - StepSeconds(cycleSeconds)) * 0.3f);

    /// <summary>
    /// Fraction of the route the pulse has covered: it advances steadily 0 → 1 while travelling
    /// and stays exactly 1 after arrival. It never decreases and never restarts.
    /// </summary>
    public static float PulseFraction(float elapsedSeconds, float cycleSeconds)
    {
        var step = StepSeconds(cycleSeconds);
        var travel = ArrivalSeconds(cycleSeconds) - step;
        if (elapsedSeconds <= step || travel <= 0f) return 0f;
        return Math.Clamp((elapsedSeconds - step) / travel, 0f, 1f);
    }

    /// <summary>
    /// True while the signal route is drawn (travelling plus the lamp hold); false once the
    /// trace has rested. The output lamp itself stays lit independently until the next stroke.
    /// </summary>
    public static bool TraceVisible(float elapsedSeconds, float cycleSeconds) =>
        elapsedSeconds < ArrivalSeconds(cycleSeconds) + HoldSeconds(cycleSeconds);
}