namespace ThePinkMile.Enigmatic.Slices.Hardware;

/// <summary>
/// App-wide demo-telemetry flag (Settings → Display). When enabled while no hardware is
/// detected, the Dashboard synthesises plausible INA219 / CPU / RAM samples so the dial
/// gauges, ring gauges and thermal graph can be demoed without a device or the stand-in
/// REST API. Values are labelled as demo in the UI; nothing here pretends to be real
/// hardware data.
/// </summary>
public static class DemoTelemetry
{
    public static bool Enabled { get; set; }
}