using System.Numerics;

namespace Materials;

/// <summary>
/// The reflectance at normal incidence that one published table gives for eight metals, as the
/// base color of a metallic material.
/// </summary>
/// <remarks>
/// <para>
/// The figures are the sRGB colors that Google's document Physically Based Rendering in Filament
/// prints in its table of F0 for common metals. The document says it computes them from the
/// complex index of refraction measured at each wavelength, by the Fresnel equation at normal
/// incidence and the CIE color matching functions under D65. The page prints no n and k and names
/// no publication for the table, so the module claims the table as the page's and no more. It
/// gives each color to two decimals, and the tests hold the rows to those figures.
/// </para>
/// <para>
/// A metal's reflectance is its base color (<see cref="Reflectance"/>), so a row is a base color
/// to use with a metallic of one, in the sRGB encoding a base color picture or factor is read in.
/// The page prints no chromium and no nickel, and the module adds neither.
/// </para>
/// </remarks>
public static class PublishedMetals
{
    /// <summary>The page every row was read from.</summary>
    public const string Source = "https://google.github.io/filament/Filament.md.html";

    /// <summary>The rows, each a metal by the label its source gives it.</summary>
    public static IReadOnlyList<MetalRow> Rows { get; } =
    [
        // Source's document, Physically Based Rendering in Filament, section Parameterization,
        // subsection Reflectance remapping, the table "F0 for common metals", its column "F0 in
        // sRGB", one row for each metal.
        new("silver", Source, new(0.97f, 0.96f, 0.91f)),
        new("aluminum", Source, new(0.91f, 0.92f, 0.92f)),
        new("titanium", Source, new(0.76f, 0.73f, 0.69f)),
        new("iron", Source, new(0.77f, 0.78f, 0.78f)),
        new("platinum", Source, new(0.83f, 0.81f, 0.78f)),
        new("gold", Source, new(1.00f, 0.85f, 0.57f)),
        new("brass", Source, new(0.98f, 0.90f, 0.59f)),
        new("copper", Source, new(0.97f, 0.74f, 0.62f)),
    ];

    /// <summary>The row of a label, or nothing where the table has none.</summary>
    /// <param name="name">The row's label.</param>
    public static MetalRow? Find(string name) => Rows.FirstOrDefault(row => row.Name == name);
}

/// <summary>A metal's reflectance at normal incidence as a published table gives it.</summary>
/// <param name="Name">The metal, by the label its source gives it, in lower case.</param>
/// <param name="Source">Where the figures were read, a page's address.</param>
/// <param name="Color">The reflectance in red, green and blue, each from zero to one, sRGB
/// encoded as a base color is.</param>
public sealed record MetalRow(string Name, string Source, Vector3 Color)
{
    /// <summary>
    /// The reflectance in linear light, each channel decoded from sRGB, which is the F0 a
    /// <see cref="SurfaceResponse"/> function takes.
    /// </summary>
    public Vector3 Linear => new(Srgb.Decode(Color.X), Srgb.Decode(Color.Y), Srgb.Decode(Color.Z));
}
