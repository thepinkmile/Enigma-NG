namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// The value domain a machine variant operates over: an ordered character set whose
/// positions (0..Size-1) are what wirings, rotor positions and ring settings address.
/// Every Enigma-NG variant (10-numeric, 26-alpha, 64-base64) owns exactly one alphabet.
/// </summary>
public sealed class MachineAlphabet
{
    /// <summary>Stable identifier used in machine definitions and variant plugins.</summary>
    public string Id { get; }

    /// <summary>Human-readable name.</summary>
    public string Name { get; }

    /// <summary>The ordered characters of the domain (no duplicates).</summary>
    public string Characters { get; }

    /// <summary>Number of values in the domain.</summary>
    public int Size => Characters.Length;

    public MachineAlphabet(string id, string name, string characters)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrEmpty(characters);
        if (characters.Distinct().Count() != characters.Length)
        {
            throw new ArgumentException($"Alphabet '{id}' contains duplicate characters.", nameof(characters));
        }

        Id = id;
        Name = name;
        Characters = characters;
    }

    /// <summary>Position of a character in the domain (case-insensitive). -1 when absent.</summary>
    public int IndexOf(char value) => Characters.IndexOf(char.ToUpperInvariant(value));

    /// <summary>The character at a domain position.</summary>
    public char At(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Size);
        return Characters[index];
    }

    /// <summary>Digits 0-9 (10-numeric rotor variant domain).</summary>
    public static MachineAlphabet Numeric10 { get; } = new("numeric-10", "Numeric 10", "0123456789");

    /// <summary>Latin A-Z (classic Enigma domain).</summary>
    public static MachineAlphabet Alpha26 { get; } = new("alpha-26", "Latin 26", "ABCDEFGHIJKLMNOPQRSTUVWXYZ");

    /// <summary>
    /// Standard base64 alphabet A-Z a-z 0-9 + / (64-character Enigma-NG custom domain).
    /// The rotor-configuration database stores permutations by position (p0..p63), so the
    /// character presentation is independent of the wiring data (see TASK_LOG A-005).
    /// </summary>
    public static MachineAlphabet Base64_64 { get; } = new(
        "base64-64", "Base64 64", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/");
}