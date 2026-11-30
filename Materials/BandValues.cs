using System.Globalization;
using System.Text.Json;

namespace Materials;

/// <summary>
/// Eight numbers, one for each octave band from 63 to 8,000 Hz, as a sound's absorption or its
/// reduction by a wall is given.
/// </summary>
/// <remarks>
/// <para>
/// A value is held by the band's index, 0 for 63 Hz up to 7 for 8,000 Hz, with the centers in
/// <see cref="Frequencies"/>. The struct holds its numbers itself, so a default value is eight
/// zeros and two values are equal where their eight numbers are.
/// </para>
/// <para>
/// Its JSON form is an array of eight numbers in band order, <c>[0.01, 0.01, ...]</c>.
/// </para>
/// </remarks>
public readonly struct BandValues : IEquatable<BandValues>
{
    /// <summary>How many bands a value holds, eight.</summary>
    public const int Count = 8;

    private static readonly float[] Centers = [63f, 125f, 250f, 500f, 1000f, 2000f, 4000f, 8000f];

    private readonly float _b0, _b1, _b2, _b3, _b4, _b5, _b6, _b7;

    /// <summary>The numbers of a value, the eight bands in order.</summary>
    /// <param name="values">Eight numbers.</param>
    /// <exception cref="ArgumentException">There are not eight.</exception>
    public BandValues(ReadOnlySpan<float> values)
    {
        if (values.Length != Count) throw new ArgumentException($"A band value holds {Count} numbers, where {values.Length} were given.", nameof(values));
        _b0 = values[0];
        _b1 = values[1];
        _b2 = values[2];
        _b3 = values[3];
        _b4 = values[4];
        _b5 = values[5];
        _b6 = values[6];
        _b7 = values[7];
    }

    /// <summary>The center of each band in hertz, 63 up to 8,000.</summary>
    public static IReadOnlyList<float> Frequencies => Centers;

    /// <summary>The number of a band.</summary>
    /// <param name="band">The band's index, 0 to 7.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index is outside 0 to 7.</exception>
    public float this[int band] => band switch
    {
        0 => _b0,
        1 => _b1,
        2 => _b2,
        3 => _b3,
        4 => _b4,
        5 => _b5,
        6 => _b6,
        7 => _b7,
        _ => throw new ArgumentOutOfRangeException(nameof(band), band, $"A band's index is 0 to {Count - 1}."),
    };

    /// <summary>The same number in every band.</summary>
    /// <param name="value">The number.</param>
    public static BandValues Uniform(float value) => new([value, value, value, value, value, value, value, value]);

    /// <summary>The eight numbers as an array, in band order.</summary>
    public float[] ToArray() => [_b0, _b1, _b2, _b3, _b4, _b5, _b6, _b7];

    /// <summary>Whether two values hold the same eight numbers.</summary>
    /// <param name="other">The other value.</param>
    public bool Equals(BandValues other) => ToArray().AsSpan().SequenceEqual(other.ToArray());

    /// <summary>Whether another object is a value holding the same eight numbers.</summary>
    /// <param name="obj">The object.</param>
    public override bool Equals(object? obj) => obj is BandValues other && Equals(other);

    /// <summary>A hash of the eight numbers, alike for values that are equal.</summary>
    public override int GetHashCode() => HashCode.Combine(_b0, _b1, _b2, _b3, HashCode.Combine(_b4, _b5, _b6, _b7));

    /// <summary>Whether two values hold the same eight numbers.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    public static bool operator ==(BandValues left, BandValues right) => left.Equals(right);

    /// <summary>Whether two values differ in a number.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    public static bool operator !=(BandValues left, BandValues right) => !left.Equals(right);

    /// <summary>The value's JSON form, an array of eight numbers.</summary>
    public string ToJson() =>
        "[" + string.Join(", ", ToArray().Select(number => number.ToString("R", CultureInfo.InvariantCulture))) + "]";

    /// <summary>Reads a value from its JSON form.</summary>
    /// <param name="json">An array of eight numbers.</param>
    /// <exception cref="InvalidDataException">The text is no array of eight numbers.</exception>
    public static BandValues FromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        try
        {
            using var document = JsonDocument.Parse(json);
            return FromElement(document.RootElement, "the value");
        }
        catch (JsonException fault)
        {
            throw new InvalidDataException($"The band value is no JSON ({fault.Message}).", fault);
        }
    }

    internal static BandValues FromElement(JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Array || element.GetArrayLength() != Count)
            throw new InvalidDataException($"{name} is no array of {Count} numbers.");
        var numbers = new float[Count];
        var at = 0;
        foreach (var item in element.EnumerateArray())
            numbers[at++] = item.ValueKind == JsonValueKind.Number && item.TryGetSingle(out var number)
                ? number
                : throw new InvalidDataException($"{name} has a part that is no number.");
        return new BandValues(numbers);
    }
}
