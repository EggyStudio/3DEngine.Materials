namespace Materials;

/// <summary>
/// Loss factors that a published table gives for building materials and metals, each row naming
/// its source and, where the sound rows hold the same material, which row that is.
/// </summary>
/// <remarks>
/// <para>
/// The loss factor is the energy a body loses in a radian of its cycle as a share of the energy it
/// holds, so a struck body's amplitude decays at half of it times the angular frequency, and it is
/// twice the viscous damping ratio. A source that prints a range is held as its two ends, and
/// <see cref="LossRow.Value"/> is their geometric mean, since loss factors differ by factors and
/// not by amounts. A figure the source prints only as a bound, such as less than 1e-3, is not a
/// row, and a cell it leaves blank is not filled in.
/// </para>
/// <para>
/// The figures were read from the page named in <see cref="Source"/>, which says it takes Table 7
/// and Table 2 from Cremer and Heckl, Structure-Borne Sound, Springer-Verlag, 1988. The book was
/// not read, so the module claims the page's figures and no more of the book. The page gives no
/// frequency for any row, and it states the kind of wave only for the metals, so a building
/// material's <see cref="LossRow.Wave"/> reads "not stated". It warns that its damping values are
/// to be used with caution, since a structure's damping is also in its joints, bearings and
/// radiation, and a body's loss factor differs from mode to mode.
/// </para>
/// </remarks>
public static class PublishedLoss
{
    /// <summary>The page every row was read from.</summary>
    public const string Source = "https://www.vibrationdata.com/tutorials_alt/damping.pdf";

    private const string Building =
        Source + ", Table 7, Mechanical Properties of Building Materials under Standards Conditions";

    private const string Metals =
        Source + ", Table 2, Dynamic Properties of Materials under Standard Conditions (approx. 20 degrees C)";

    /// <summary>The rows, each a material and a kind of wave as its source labels them.</summary>
    public static IReadOnlyList<LossRow> Rows { get; } =
    [
        // The source's Table 7, one row for each printed material, in its order.
        new("asbestos concrete", Building, "not stated", 0.7e-2f, 2e-2f, null),
        new("asphalt, modulus 7.7e+10 dyne/cm2", Building, "not stated", 0.38f, 0.38f, null),
        new("asphalt, modulus 12e+10 dyne/cm2", Building, "not stated", 0.21f, 0.21f, null),
        new("asphalt, modulus 21e+10 dyne/cm2", Building, "not stated", 0.055f, 0.055f, null),
        new("oak", Building, "not stated", 1e-2f, 1e-2f, null),
        new("fiber mats", Building, "not stated", 0.1f, 0.1f, null),
        new("fir", Building, "not stated", 8e-3f, 8e-3f, null),
        new("felt", Building, "not stated", 6e-2f, 6e-2f, null),
        new("gypsum board", Building, "not stated", 6e-3f, 6e-3f, PublishedReduction.Rows[0].Name),
        new("glass", Building, "not stated", 0.6e-3f, 2e-3f, PublishedAbsorption.Rows[3].Name),
        new("pressed-wood panels", Building, "not stated", 1e-2f, 3e-2f, null),
        new("plaster", Building, "not stated", 2e-2f, 5e-2f, null),
        new("cork", Building, "not stated", 0.13f, 0.17f, null),
        new("light concrete", Building, "not stated", 1.5e-2f, 1.5e-2f, null),
        new("plexiglas", Building, "not stated", 2e-2f, 4e-2f, null),
        new("porous concrete", Building, "not stated", 1e-2f, 1e-2f, null),
        new("sand, dry", Building, "not stated", 0.06f, 0.12f, null),
        new("dense concrete", Building, "not stated", 4e-3f, 8e-3f, null),
        new("plywood", Building, "not stated", 1.3e-2f, 1.3e-2f, null),
        new("brick", Building, "not stated", 1e-2f, 2e-2f, null),

        // The source's Table 2, a row for each printed figure of the metals the module has an F0
        // for, the flexural column and the longitudinal column apart. A cell the table prints as a
        // bound, or leaves blank, is not a row.
        new("aluminum", Metals, "flexural", 1e-4f, 1e-4f, null),
        new("aluminum", Metals, "longitudinal", 0.3e-5f, 10e-5f, null),
        new("iron", Metals, "flexural", 2e-4f, 6e-4f, null),
        new("iron", Metals, "longitudinal", 1e-4f, 4e-4f, null),
        new("gold", Metals, "longitudinal", 3e-4f, 3e-4f, null),
        new("copper, polycrystalline", Metals, "flexural", 2e-3f, 2e-3f, null),
        new("copper, polycrystalline", Metals, "longitudinal", 2e-3f, 2e-3f, null),
        new("brass", Metals, "longitudinal", 0.2e-3f, 1e-3f, null),
        new("silver", Metals, "longitudinal", 4e-4f, 4e-4f, null),
        new("steel", Metals, "longitudinal", 0.2e-4f, 3e-4f, null),
    ];

    /// <summary>The row of a material and a kind of wave, or nothing where none is given.</summary>
    /// <param name="name">The row's label.</param>
    /// <param name="wave">The kind of wave, "flexural" or "longitudinal", or "not stated" for a
    /// building material.</param>
    public static LossRow? Find(string name, string wave = "not stated") =>
        Rows.FirstOrDefault(row => row.Name == name && row.Wave == wave);

    /// <summary>The row that stands for a sound row, or nothing where the table has none.</summary>
    /// <param name="soundRow">The label of a <see cref="PublishedAbsorption"/> or
    /// <see cref="PublishedReduction"/> row.</param>
    public static LossRow? ForSoundRow(string soundRow) =>
        Rows.FirstOrDefault(row => row.SoundRow == soundRow);
}

/// <summary>A material's loss factor as a published table gives it.</summary>
/// <param name="Name">The material, by the label its source gives it, in lower case.</param>
/// <param name="Source">Where the figure was read, a page's address and the table in it.</param>
/// <param name="Wave">The kind of wave the figure is of, "flexural" or "longitudinal", or "not
/// stated" where the source does not say.</param>
/// <param name="Low">The least loss factor the source prints, above zero.</param>
/// <param name="High">The greatest loss factor the source prints, the same as
/// <paramref name="Low"/> where it prints one figure.</param>
/// <param name="SoundRow">The label of the sound row this material is, or <c>null</c> where no row
/// of <see cref="PublishedAbsorption"/> or <see cref="PublishedReduction"/> is made of it.</param>
public sealed record LossRow(
    string Name, string Source, string Wave, float Low, float High, string? SoundRow)
{
    /// <summary>
    /// The loss factor to use, the figure itself where the source prints one and the geometric mean
    /// of the two ends where it prints a range.
    /// </summary>
    public float Value => Low == High ? Low : MathF.Sqrt(Low * High);
}
