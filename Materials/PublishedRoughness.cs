namespace Materials;

/// <summary>
/// The roughness that a published fit of measured metals gives for six of them, as the Beckmann
/// slope the fit printed and the GGX roughness that matches its lobe.
/// </summary>
/// <remarks>
/// <para>
/// The slopes are the m of the Cook-Torrance row of each material's "Fitted Parameters/Error"
/// table in Ngan, Durand and Matusik, Experimental Analysis of BRDF Models, Eurographics Symposium
/// on Rendering 2005, in the supplement Complete Fitting Results. Each is a fit to the MERL
/// samples of that metal, so it holds the fitting's error, which is large for the shiny ones, and
/// <see cref="RoughnessRow.FitError"/> is the error the supplement prints beside it. It is not a
/// measurement of the metal's surface, and the module claims no more of it than that.
/// </para>
/// <para>
/// A Beckmann slope is not a GGX roughness, since a GGX lobe has a longer tail, so
/// <see cref="GgxAlpha"/> fits one lobe to the other by least squares on the cube roots of the two
/// distributions, which holds the tail from being lost to the peak, over the half angles from zero
/// to twice the slope. The fit is the module's and the supplement does not print it. The roughness
/// a material holds is the square root of that alpha, since <see cref="SurfaceResponse.Alpha"/>
/// squares it. The six slopes lie between 0.0067 and 0.042, so their roughness is 0.08 to 0.20,
/// above <see cref="SurfaceResponse.LeastRoughnessFullPrecision"/> in all six and under
/// <see cref="SurfaceResponse.LeastRoughnessHalfPrecision"/> in four, which a half-precision
/// shader clamps.
/// </para>
/// </remarks>
public static class PublishedRoughness
{
    /// <summary>The document every row was read from.</summary>
    public const string Source =
        "J. Ngan, F. Durand and W. Matusik, Experimental Analysis of BRDF Models, Eurographics Symposium on "
        + "Rendering 2005, supplement Complete Fitting Results";

    /// <summary>The rows, each a metal by the name its source gives it.</summary>
    public static IReadOnlyList<RoughnessRow> Rows { get; } =
    [
        // Source's material aluminium, Cook-Torrance row of Fitted Parameters/Error, p1 = m.
        new("aluminium", Source, 0.00776f, 0.36f),
        // Source's material brass, the same row.
        new("brass", Source, 0.00668f, 0.41f),
        // Source's material chrome, the same row.
        new("chrome", Source, 0.00935f, 0.557f),
        // Source's material chrome-steel, the same row.
        new("chrome-steel", Source, 0.00718f, 0.4f),
        // Source's material nickel, the same row.
        new("nickel", Source, 0.0424f, 0.114f),
        // Source's material steel, the same row.
        new("steel", Source, 0.00714f, 0.314f),
    ];

    /// <summary>The row of a name, or nothing where the source has none.</summary>
    /// <param name="name">The material's name in the source.</param>
    public static RoughnessRow? Find(string name) => Rows.FirstOrDefault(row => row.Name == name);

    /// <summary>
    /// The GGX alpha whose lobe lies nearest a Beckmann lobe of a slope, by the fit the remarks
    /// describe.
    /// </summary>
    /// <param name="slope">The Beckmann slope m, above zero and no more than one.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The slope is not above zero or is above one.
    /// </exception>
    public static float GgxAlpha(float slope)
    {
        if (!(slope > 0 && slope <= 1)) throw new ArgumentOutOfRangeException(nameof(slope), slope, "A slope above zero and no more than one belongs.");
        double m = slope, low = 0.2 * m, high = 3.0 * m;
        double golden = (Math.Sqrt(5.0) - 1.0) / 2.0;
        for (var round = 0; round < 80; round++)
        {
            double a = high - golden * (high - low), b = low + golden * (high - low);
            if (Misfit(a, m) < Misfit(b, m)) high = b;
            else low = a;
        }

        return (float)((low + high) / 2.0);
    }

    /// <summary>
    /// The mean squared difference of the cube roots of the GGX and the Beckmann distributions,
    /// over the half angles from zero to twice the slope, 201 of them.
    /// </summary>
    /// <param name="alpha">The GGX alpha.</param>
    /// <param name="slope">The Beckmann slope.</param>
    public static double Misfit(double alpha, double slope)
    {
        const int steps = 200;
        double top = Math.Min(2.0 * slope, Math.PI / 2.0 * 0.99), total = 0.0;
        for (var i = 0; i <= steps; i++)
        {
            var angle = top * i / steps;
            double cos = Math.Cos(angle), tan = Math.Tan(angle), cos4 = cos * cos * cos * cos;
            var beckmann = Math.Exp(-tan * tan / (slope * slope)) / (Math.PI * slope * slope * cos4);
            var denominator = alpha * alpha + tan * tan;
            var ggx = alpha * alpha / (Math.PI * cos4 * denominator * denominator);
            var difference = Math.Cbrt(ggx) - Math.Cbrt(beckmann);
            total += difference * difference;
        }

        return total / (steps + 1);
    }
}

/// <summary>A metal's roughness as a published fit gives it.</summary>
/// <param name="Name">The material, by the name its source gives it.</param>
/// <param name="Source">Where the figures were read, a document and the place in it.</param>
/// <param name="BeckmannSlope">The slope m of the Cook-Torrance fit, above zero.</param>
/// <param name="FitError">The error the source prints for that fit.</param>
public sealed record RoughnessRow(string Name, string Source, float BeckmannSlope, float FitError)
{
    /// <summary>
    /// The GGX alpha that matches the lobe, as <see cref="PublishedRoughness.GgxAlpha"/> fits it.
    /// </summary>
    public float Alpha => PublishedRoughness.GgxAlpha(BeckmannSlope);

    /// <summary>
    /// The roughness to give a material, the square root of <see cref="Alpha"/> since
    /// <see cref="SurfaceResponse.Alpha"/> squares it.
    /// </summary>
    public float Roughness => MathF.Sqrt(Alpha);
}
