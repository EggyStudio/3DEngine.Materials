namespace Materials;

/// <summary>
/// How a surface treats sound, the share of energy a bounce takes by octave band, how many decibels
/// a wall of it holds back, and how much of what bounces is scattered.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Absorption"/> is the share of the energy that arrives and is not sent back, from zero
/// to one in each band, so a value of 0.2 sends back 0.8. <see cref="ReductionIndex"/> is the sound
/// reduction index R in decibels of a wall of the surface at <see cref="ReferenceThickness"/>, the
/// thickness the measurement was made at, in meters, so an engine that builds a wall of another
/// thickness scales it by a law of its own. <see cref="Scattering"/> is the share of the sent-back
/// energy that leaves in no mirror direction, from zero to one. <see cref="LossFactor"/> is how
/// fast a struck body's own vibration dies away, the energy it loses in a radian of its cycle as a
/// share of the energy it holds, which is twice its viscous damping ratio.
/// </para>
/// <para>
/// The module gives the numbers and takes no part in any acoustic model that uses them.
/// </para>
/// </remarks>
/// <param name="Absorption">The share of energy a bounce takes in each band, zero to one.</param>
/// <param name="ReductionIndex">The sound reduction index in decibels in each band, zero or
/// more.</param>
/// <param name="ReferenceThickness">The thickness in meters the reduction index was measured at,
/// above zero.</param>
/// <param name="Scattering">The share of sent-back energy that is scattered, zero to one.</param>
public sealed record MaterialSound(BandValues Absorption, BandValues ReductionIndex, float ReferenceThickness, float Scattering)
{
    /// <summary>
    /// The loss factor of the material's own vibration, above zero, or <c>null</c> where no source
    /// gives one.
    /// </summary>
    /// <remarks>
    /// A struck body's amplitude falls off at half of it times the angular frequency. It is one
    /// number and not a band, since a source such as <see cref="PublishedLoss"/> gives one figure
    /// for a material and none for a band.
    /// </remarks>
    public float? LossFactor { get; init; }

    /// <summary>Each rule the sound breaks, a sentence each, or none.</summary>
    public IReadOnlyList<string> Problems()
    {
        var problems = new List<string>();
        for (var band = 0; band < BandValues.Count; band++)
        {
            var share = Absorption[band];
            if (!(share >= 0 && share <= 1))
                problems.Add($"Absorption at {BandValues.Frequencies[band]} Hz is {share}, where 0 to 1 belongs.");
            var index = ReductionIndex[band];
            if (!(index >= 0 && float.IsFinite(index)))
                problems.Add($"ReductionIndex at {BandValues.Frequencies[band]} Hz is {index}, where a finite number of zero or more belongs.");
        }

        if (!(ReferenceThickness > 0 && float.IsFinite(ReferenceThickness)))
            problems.Add($"{nameof(ReferenceThickness)} is {ReferenceThickness}, where a finite number above zero belongs.");
        if (!(Scattering >= 0 && Scattering <= 1))
            problems.Add($"{nameof(Scattering)} is {Scattering}, where 0 to 1 belongs.");
        if (LossFactor is { } loss && !(loss > 0 && float.IsFinite(loss)))
            problems.Add($"{nameof(LossFactor)} is {loss}, where a finite number above zero belongs.");
        return problems;
    }
}
