namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// A validated permutation over a domain of <see cref="Size"/> positions. Rotor wirings,
/// plugboard mappings and reflector mappings are all wirings; plugboards and reflectors
/// are additionally required to be involutions (self-inverse pairings).
/// </summary>
public sealed class Wiring
{
    private readonly int[] _map;
    private readonly int[] _inverse;

    /// <summary>Domain size the wiring permutes.</summary>
    public int Size => _map.Length;

    /// <summary>Output position for an input position.</summary>
    public int this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(index, 0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Size);
            return _map[index];
        }
    }

    public Wiring(int[] map)
    {
        ArgumentNullException.ThrowIfNull(map);
        if (map.Length == 0) throw new ArgumentException("Wiring must not be empty.", nameof(map));
        if (map.Any(v => v < 0 || v >= map.Length))
        {
            throw new ArgumentException("Wiring values must all be within [0, Size).", nameof(map));
        }

        var seen = new bool[map.Length];
        foreach (var v in map)
        {
            if (seen[v]) throw new ArgumentException("Wiring must be a permutation (no duplicate outputs).", nameof(map));
            seen[v] = true;
        }

        _map = (int[])map.Clone();
        _inverse = new int[map.Length];
        for (var i = 0; i < _map.Length; i++) _inverse[_map[i]] = i;
    }

    /// <summary>The identity wiring (input position passes through unchanged).</summary>
    public static Wiring Identity(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        return new Wiring(Enumerable.Range(0, size).ToArray());
    }

    /// <summary>
    /// Builds a wiring from a character map string over an alphabet: position i maps to the
    /// alphabet position of map[i] (e.g. rotor I over A-Z: "EKMFLGDQVZNTOWYHXUSPAIBRCJ").
    /// </summary>
    public static Wiring FromCharacterMap(string map, MachineAlphabet alphabet)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(alphabet);
        if (map.Length != alphabet.Size)
        {
            throw new ArgumentException($"Character map length {map.Length} does not match alphabet '{alphabet.Id}' size {alphabet.Size}.", nameof(map));
        }

        var values = new int[map.Length];
        for (var i = 0; i < map.Length; i++)
        {
            var v = alphabet.IndexOf(map[i]);
            if (v < 0) throw new ArgumentException($"Character '{map[i]}' at position {i} is not in alphabet '{alphabet.Id}'.", nameof(map));
            values[i] = v;
        }

        return new Wiring(values);
    }

    /// <summary>The inverse wiring (undoes this mapping).</summary>
    public Wiring Inverse() => new(_inverse);

    /// <summary>True when the wiring is its own inverse (valid plugboard/reflector pairing).</summary>
    public bool IsInvolution
    {
        get
        {
            for (var i = 0; i < Size; i++)
            {
                if (_map[_map[i]] != i) return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Builds an involution wiring from disjoint position pairs (plugboard). Unpaired
    /// positions map to themselves.
    /// </summary>
    public static Wiring FromPairs(int size, params (int A, int B)[] pairs)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentNullException.ThrowIfNull(pairs);

        var map = Enumerable.Range(0, size).ToArray();
        var used = new bool[size];
        foreach (var (a, b) in pairs)
        {
            if (a < 0 || a >= size || b < 0 || b >= size)
            {
                throw new ArgumentException($"Plugboard pair ({a},{b}) is outside [0,{size}).", nameof(pairs));
            }

            if (a == b) throw new ArgumentException($"Plugboard pair ({a},{b}) must connect two different positions.", nameof(pairs));
            if (used[a] || used[b]) throw new ArgumentException($"Plugboard position reused in pair ({a},{b}).", nameof(pairs));
            used[a] = used[b] = true;
            map[a] = b;
            map[b] = a;
        }

        return new Wiring(map);
    }
}