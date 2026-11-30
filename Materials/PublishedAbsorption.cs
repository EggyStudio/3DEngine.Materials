namespace Materials;

/// <summary>
/// Absorption coefficients by octave band that a published table gives for a few common surfaces,
/// each row naming its source and which bands the source gives.
/// </summary>
/// <remarks>
/// <para>
/// A band the source does not give is <c>null</c> in <see cref="AbsorptionRow.Absorption"/> and is
/// never filled in, since a number nobody measured would read as one that was. The rows below come
/// from one table, whose six bands run from 125 to 4,000 Hz, so the 63 and the 8,000 Hz bands are
/// not given in any of them.
/// </para>
/// <para>
/// Each figure was read from the page named in <see cref="Source"/> and is held to it by the
/// tests, to the figure. The page names no book or year as its origin, so the table is the page's
/// and the module claims no more of it than that.
/// </para>
/// </remarks>
public static class PublishedAbsorption
{
    /// <summary>The page every row was read from.</summary>
    public const string Source = "https://sengpielaudio.com/calculator-RT60Coeff.htm";

    /// <summary>The rows, each a surface by the label its source gives it.</summary>
    public static IReadOnlyList<AbsorptionRow> Rows { get; } =
    [
        // Source's section Miscellaneous Material, row "water or ice surface".
        new("water or ice surface", Source, Given(0.008f, 0.008f, 0.013f, 0.015f, 0.020f, 0.025f)),
        // Source's section Floor Materials, row "carpet on concrete".
        new("carpet on concrete", Source, Given(0.02f, 0.06f, 0.14f, 0.37f, 0.60f, 0.65f)),
        // Source's section Floor Materials, row "concrete or tile".
        new("concrete or tile", Source, Given(0.01f, 0.01f, 0.015f, 0.02f, 0.02f, 0.02f)),
        // Source's section Wall Materials, row "Glass: 1/4'' plate large".
        new("glass, 1/4 inch plate, large", Source, Given(0.18f, 0.06f, 0.04f, 0.03f, 0.02f, 0.02f)),
    ];

    /// <summary>The row of a label, or nothing where the table has none.</summary>
    /// <param name="name">The row's label.</param>
    public static AbsorptionRow? Find(string name) => Rows.FirstOrDefault(row => row.Name == name);

    // The six bands of 125 to 4,000 Hz, in the eight bands with the first and last not given.
    private static IReadOnlyList<float?> Given(float b125, float b250, float b500, float b1000, float b2000, float b4000) =>
        [null, b125, b250, b500, b1000, b2000, b4000, null];
}

/// <summary>A surface's absorption by octave band as a published table gives it.</summary>
/// <param name="Name">The surface, by the label its source gives.</param>
/// <param name="Source">Where the figures were read, a page's address.</param>
/// <param name="Absorption">The share of energy a bounce takes in each of the eight bands from 63
/// to 8,000 Hz, <c>null</c> where the source gives none.</param>
public sealed record AbsorptionRow(string Name, string Source, IReadOnlyList<float?> Absorption)
{
    /// <summary>Whether the source gives a band.</summary>
    /// <param name="band">The band's index, 0 for 63 Hz to 7 for 8,000 Hz.</param>
    public bool IsGiven(int band) => Absorption[band] is not null;

    /// <summary>
    /// The row as a <see cref="BandValues"/>, which holds a number in every band, so a row that
    /// leaves a band not given is refused.
    /// </summary>
    /// <exception cref="InvalidOperationException">A band is not given.</exception>
    public BandValues ToBandValues() =>
        Absorption.All(share => share is not null)
            ? new BandValues([.. Absorption.Select(share => share!.Value)])
            : throw new InvalidOperationException($"{Name} leaves a band not given, where a band value holds all eight.");
}
