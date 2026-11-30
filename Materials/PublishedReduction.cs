namespace Materials;

/// <summary>
/// Sound reduction indices by octave band that published measurements give for two walls, each row
/// naming its source, the thickness it was measured at and which bands the source gives.
/// </summary>
/// <remarks>
/// <para>
/// A band the source does not give is <c>null</c> in <see cref="ReductionRow.ReductionIndex"/> and
/// is never filled in. Both sources stop at 6,300 Hz, so the 8,000 Hz band is not given in either
/// row. Each source prints one-third octaves, and an octave's figure is the one-third octave at its
/// center as printed, not an average of the three.
/// </para>
/// <para>
/// The figures were read from the pages the rows name by the module that asked for them, and are
/// held to that reading by the tests, to the figure. They were not read again here. Each row's
/// thickness is the one the wall was measured at, so a wall of another thickness is not a scale of
/// it by the mass law, least of all the hollow stud wall.
/// </para>
/// </remarks>
public static class PublishedReduction
{
    /// <summary>The rows, each a wall by the label its source gives it.</summary>
    public static IReadOnlyList<ReductionRow> Rows { get; } =
    [
        // Halliwell, Nightingale, Warnock and Birta, "Gypsum Board Walls: Transmission Loss Data",
        // National Research Council Canada, Institute for Research in Construction, Internal Report
        // IRC-IR-761, March 1998, DOI 10.4224/20331556, printed page 256, specimen
        // G16_SS65(406)_G16, TestID TL-93-057, STC 35, measured in reverberation chambers. Two
        // 16 mm type X boards on 65 mm steel studs at 406 mm with no insulation, printed 97 mm
        // thick, 11.0 and 10.9 kg a square meter a board. A hollow wall, so no mass law scales it.
        new(
            "gypsum board stud wall, 16 mm type X, 65 mm steel studs at 406 mm, no insulation",
            "R. E. Halliwell, T. R. T. Nightingale, A. C. C. Warnock and J. A. Birta, Gypsum Board Walls: Transmission Loss Data, "
            + "NRC Canada, IRC-IR-761, March 1998, DOI 10.4224/20331556, printed page 256, TL-93-057",
            0.097f,
            Given(16.0f, 11.2f, 29.4f, 42.8f, 54.5f, 37.1f, 45.5f)),
        // Warnock, "Walls of slotted blocks and gypsum board", J. Acoust. Soc. Am. 94(5), November
        // 1993, Table I, test 54 (bare, bare, STC 49), page 2717, measured per ASTM E90. Bare 140
        // mm slotted concrete blocks with no finish on either side. The table gives no density.
        new(
            "concrete block wall, bare 140 mm slotted blocks, no finish",
            "A. C. C. Warnock, Walls of slotted blocks and gypsum board, J. Acoust. Soc. Am. 94(5), "
            + "November 1993, Table I, test 54, page 2717",
            0.14f,
            Given(32f, 28f, 39f, 47f, 55f, 59f, 56f)),
    ];

    /// <summary>The row of a label, or nothing where the table has none.</summary>
    /// <param name="name">The row's label.</param>
    public static ReductionRow? Find(string name) => Rows.FirstOrDefault(row => row.Name == name);

    // The seven bands of 63 to 4,000 Hz, in the eight bands with the last not given.
    private static IReadOnlyList<float?> Given(float b63, float b125, float b250, float b500, float b1000, float b2000, float b4000) =>
        [b63, b125, b250, b500, b1000, b2000, b4000, null];
}

/// <summary>
/// A wall's sound reduction index by octave band as a published measurement gives it.
/// </summary>
/// <param name="Name">The wall, by the label its source gives it.</param>
/// <param name="Source">Where the figures were read, a publication and the place in it.</param>
/// <param name="Thickness">The thickness in meters the figures were measured at.</param>
/// <param name="ReductionIndex">The decibels the wall holds back in each of the eight bands from 63
/// to 8,000 Hz, <c>null</c> where the source gives none.</param>
public sealed record ReductionRow(string Name, string Source, float Thickness, IReadOnlyList<float?> ReductionIndex)
{
    /// <summary>Whether the source gives a band.</summary>
    /// <param name="band">The band's index, 0 for 63 Hz to 7 for 8,000 Hz.</param>
    public bool IsGiven(int band) => ReductionIndex[band] is not null;

    /// <summary>
    /// The row as a <see cref="BandValues"/>, which holds a number in every band, so a row that
    /// leaves a band not given is refused.
    /// </summary>
    /// <exception cref="InvalidOperationException">A band is not given.</exception>
    public BandValues ToBandValues() =>
        ReductionIndex.All(decibels => decibels is not null)
            ? new BandValues([.. ReductionIndex.Select(decibels => decibels!.Value)])
            : throw new InvalidOperationException($"{Name} leaves a band not given, where a band value holds all eight.");
}
