using System.Numerics;

namespace Materials;

/// <summary>
/// What a surface is, in glTF 2.0's metallic-roughness terms and its extensions', each factor and
/// the picture that scales it, so an engine of any shading model reads the quantities it names.
/// </summary>
/// <remarks>
/// <para>
/// A factor multiplies the channel its role's picture holds, as glTF's factors do, and stands alone
/// where no picture holds the role. A color in numbers is linear, the BT.709 primaries with a D65
/// white and no transfer curve, where a picture of a color is sRGB. The emitted light is in
/// candelas a square meter, or glTF's unitless factor times its strength where EmissiveUnit says
/// so, which an engine scales by a convention of its own.
/// </para>
/// <para>
/// Where nothing is given the surface is a rough white dielectric, a metallic of zero and a
/// roughness of one, reflecting <see cref="Materials.Reflectance.Dielectric"/> head on.
/// </para>
/// </remarks>
public sealed record MaterialDescription
{
    /// <summary>The base color in linear numbers from zero to one, with the opacity in W.</summary>
    public Vector4 BaseColor { get; init; } = Vector4.One;

    /// <summary>How metal the surface is, from zero to one.</summary>
    public float Metallic { get; init; }

    /// <summary>
    /// glTF's perceptual roughness from zero to one, whose square is GGX's alpha.
    /// </summary>
    public float Roughness { get; init; } = 1f;

    /// <summary>
    /// The share of light a dielectric reflects at normal incidence, from zero to below one, as
    /// <see cref="Materials.Reflectance"/> converts it, a metal taking its reflectance from its
    /// base color instead.
    /// </summary>
    public float Reflectance { get; init; } = Materials.Reflectance.Dielectric;

    /// <summary>
    /// The light the surface emits, linear RGB in the unit <see cref="EmissiveUnit"/> names,
    /// candelas a square meter where nothing else is said.
    /// </summary>
    public Vector3 Emissive { get; init; }

    /// <summary>
    /// What <see cref="Emissive"/> is measured in, a luminance or glTF's unitless factor times its
    /// strength.
    /// </summary>
    public EmissiveUnit EmissiveUnit { get; init; } = EmissiveUnit.Luminance;

    /// <summary>
    /// How far the normal map tilts the surface, glTF's scale, one as the map gives it.
    /// </summary>
    public float NormalScale { get; init; } = 1f;

    /// <summary>
    /// How much the occlusion map darkens the light from all around, from zero for none to one for
    /// all it says.
    /// </summary>
    public float OcclusionStrength { get; init; } = 1f;

    /// <summary>
    /// The share of light let through the surface and scattered, from zero to one, as glTF's
    /// <c>KHR_materials_diffuse_transmission</c> names it.
    /// </summary>
    public float DiffuseTransmission { get; init; }

    /// <summary>
    /// How much of a clear coat covers the surface, from zero for none to one for all of it, as
    /// glTF's <c>KHR_materials_clearcoat</c> names it.
    /// </summary>
    /// <remarks>
    /// The coat is a thin dielectric of index 1.5 over the whole surface, so the extension fixes
    /// its reflectance rather than leaving it to <see cref="Reflectance"/>.
    /// </remarks>
    public float Clearcoat { get; init; }

    /// <summary>
    /// The perceptual roughness of the clear coat, from zero to one, its square the coat's GGX
    /// alpha.
    /// </summary>
    public float ClearcoatRoughness { get; init; }

    /// <summary>
    /// The color of the sheen on the surface's fibers in linear numbers from zero to one, black
    /// for none, as glTF's <c>KHR_materials_sheen</c> names it.
    /// </summary>
    /// <remarks>
    /// The sheen is a lobe that is brightest toward a grazing angle, which cloth and velvet show,
    /// laid over the base, so what the base keeps falls by the sheen's own albedo.
    /// </remarks>
    public Vector3 SheenColor { get; init; }

    /// <summary>
    /// The perceptual roughness of the sheen, from zero to one, its square the lobe's alpha.
    /// </summary>
    public float SheenRoughness { get; init; }

    /// <summary>
    /// How strong the dielectric's specular reflection is, one for the full reflectance as
    /// <see cref="Reflectance"/> gives it and zero for none, as glTF's
    /// <c>KHR_materials_specular</c> names it.
    /// </summary>
    /// <remarks>
    /// The extension fixes no upper bound, and a strength over one raises the reflectance at a
    /// grazing angle over one's worth of light. The metal is not affected.
    /// </remarks>
    public float SpecularStrength { get; init; } = 1f;

    /// <summary>
    /// The color the dielectric's reflectance at normal incidence is multiplied by, white for
    /// none, in linear numbers.
    /// </summary>
    /// <remarks>
    /// The extension allows a channel over one, which the product with the reflectance is held to
    /// one after. The metal is not affected.
    /// </remarks>
    public Vector3 SpecularColor { get; init; } = Vector3.One;

    /// <summary>
    /// How anisotropic the surface's highlight is, from zero for round to one for the most
    /// stretched, as glTF's <c>KHR_materials_anisotropy</c> names it.
    /// </summary>
    /// <remarks>
    /// The highlight stretches along a direction in the surface's tangent plane, which brushed
    /// metal and hair show, and the roughness is its width across that direction. The mesh needs a
    /// tangent for the direction to mean anything.
    /// </remarks>
    public float AnisotropyStrength { get; init; }

    /// <summary>
    /// The angle in radians, counter-clockwise from the tangent toward the bitangent, that the
    /// direction of the stretch is turned by, which the anisotropy picture's own direction is read
    /// with when there is one.
    /// </summary>
    public float AnisotropyRotation { get; init; }

    /// <summary>
    /// How thick the volume beneath the surface is, in meters of the mesh's coordinate space, zero
    /// for a thin-walled surface, as glTF's <c>KHR_materials_volume</c> names it.
    /// </summary>
    /// <remarks>
    /// The extension gives the thickness in the mesh's own space and scales it with the node that
    /// holds the mesh, which a description does not know, so an engine multiplies it by the node's
    /// scale. The picture's green multiplies it, as the extension has it.
    /// </remarks>
    public float Thickness { get; init; }

    /// <summary>
    /// The average distance light travels in the medium before it is absorbed, in meters of the
    /// world, as glTF's <c>KHR_materials_volume</c> names it, infinite for a medium that absorbs
    /// none.
    /// </summary>
    public float AttenuationDistance { get; init; } = float.PositiveInfinity;

    /// <summary>
    /// The color white light turns into on reaching <see cref="AttenuationDistance"/>, in linear
    /// numbers from zero to one, white for none.
    /// </summary>
    public Vector3 AttenuationColor { get; init; } = Vector3.One;

    /// <summary>How the opacity is read.</summary>
    public AlphaMode AlphaMode { get; init; } = AlphaMode.Opaque;

    /// <summary>
    /// The opacity a texel reaches to be drawn under <see cref="AlphaMode.Mask"/>.
    /// </summary>
    public float AlphaCutoff { get; init; } = 0.5f;

    /// <summary>Whether the surface is seen from behind as well as from the front.</summary>
    public bool DoubleSided { get; init; }

    /// <summary>The pictures that scale the factors, no role held by two of them.</summary>
    public IReadOnlyList<MaterialPicture> Pictures { get; init; } = [];

    /// <summary>How the surface treats sound, or nothing where the material says none.</summary>
    public MaterialSound? Sound { get; init; }

    /// <summary>What a body of the material is, or nothing where the material says none.</summary>
    public MaterialBody? Body { get; init; }

    /// <summary>
    /// Whether two descriptions hold the same factors, the same pictures in the same order and the
    /// same sound and body.
    /// </summary>
    /// <param name="other">The other description.</param>
    public bool Equals(MaterialDescription? other) =>
        other is not null && BaseColor == other.BaseColor && Metallic == other.Metallic && Roughness == other.Roughness
        && Reflectance == other.Reflectance && Emissive == other.Emissive && EmissiveUnit == other.EmissiveUnit
        && NormalScale == other.NormalScale && OcclusionStrength == other.OcclusionStrength
        && DiffuseTransmission == other.DiffuseTransmission && Clearcoat == other.Clearcoat
        && ClearcoatRoughness == other.ClearcoatRoughness && SheenColor == other.SheenColor
        && SheenRoughness == other.SheenRoughness && SpecularStrength == other.SpecularStrength
        && SpecularColor == other.SpecularColor && AnisotropyStrength == other.AnisotropyStrength
        && AnisotropyRotation == other.AnisotropyRotation && Thickness == other.Thickness
        && AttenuationDistance == other.AttenuationDistance && AttenuationColor == other.AttenuationColor
        && AlphaMode == other.AlphaMode
        && AlphaCutoff == other.AlphaCutoff && DoubleSided == other.DoubleSided && Pictures.SequenceEqual(other.Pictures)
        && Equals(Sound, other.Sound) && Equals(Body, other.Body);

    /// <summary>
    /// A hash of the factors, the pictures, the sound and the body, alike for descriptions
    /// <see cref="Equals(MaterialDescription?)"/> holds the same.
    /// </summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(BaseColor);
        hash.Add(Metallic);
        hash.Add(Roughness);
        hash.Add(Reflectance);
        hash.Add(Emissive);
        hash.Add(EmissiveUnit);
        hash.Add(NormalScale);
        hash.Add(OcclusionStrength);
        hash.Add(DiffuseTransmission);
        hash.Add(Clearcoat);
        hash.Add(ClearcoatRoughness);
        hash.Add(SheenColor);
        hash.Add(SheenRoughness);
        hash.Add(SpecularStrength);
        hash.Add(SpecularColor);
        hash.Add(AnisotropyStrength);
        hash.Add(AnisotropyRotation);
        hash.Add(Thickness);
        hash.Add(AttenuationDistance);
        hash.Add(AttenuationColor);
        hash.Add(AlphaMode);
        hash.Add(AlphaCutoff);
        hash.Add(DoubleSided);
        foreach (var picture in Pictures) hash.Add(picture);
        hash.Add(Sound);
        hash.Add(Body);
        return hash.ToHashCode();
    }

    /// <summary>
    /// The picture that holds a role and the channel the role stands in, or nothing where none
    /// does.
    /// </summary>
    /// <param name="role">The role.</param>
    public (MaterialPicture Picture, int Channel)? PictureOf(PictureRole role)
    {
        foreach (var picture in Pictures)
            if (picture.Layout.ChannelOf(role) is { } channel)
                return (picture, channel);
        return null;
    }

    /// <summary>Each rule the description breaks, a sentence each, or none.</summary>
    public IReadOnlyList<string> Problems()
    {
        var problems = new List<string>();
        void Within(string name, float value, float low, float high)
        {
            if (!(value >= low && value <= high)) problems.Add($"{name} is {value}, where {low} to {high} belongs.");
        }

        Within("BaseColor.X", BaseColor.X, 0, 1);
        Within("BaseColor.Y", BaseColor.Y, 0, 1);
        Within("BaseColor.Z", BaseColor.Z, 0, 1);
        Within("BaseColor.W", BaseColor.W, 0, 1);
        Within(nameof(Metallic), Metallic, 0, 1);
        Within(nameof(Roughness), Roughness, 0, 1);
        Within(nameof(Reflectance), Reflectance, 0, 0.999f);
        Within(nameof(OcclusionStrength), OcclusionStrength, 0, 1);
        Within(nameof(DiffuseTransmission), DiffuseTransmission, 0, 1);
        Within(nameof(Clearcoat), Clearcoat, 0, 1);
        Within(nameof(ClearcoatRoughness), ClearcoatRoughness, 0, 1);
        Within("SheenColor.X", SheenColor.X, 0, 1);
        Within("SheenColor.Y", SheenColor.Y, 0, 1);
        Within("SheenColor.Z", SheenColor.Z, 0, 1);
        Within(nameof(SheenRoughness), SheenRoughness, 0, 1);
        Within(nameof(SpecularStrength), SpecularStrength, 0, float.MaxValue);
        Within("SpecularColor.X", SpecularColor.X, 0, float.MaxValue);
        Within("SpecularColor.Y", SpecularColor.Y, 0, float.MaxValue);
        Within("SpecularColor.Z", SpecularColor.Z, 0, float.MaxValue);
        Within(nameof(AnisotropyStrength), AnisotropyStrength, 0, 1);
        if (!float.IsFinite(AnisotropyRotation)) problems.Add($"AnisotropyRotation is {AnisotropyRotation}, where a finite number belongs.");
        Within(nameof(Thickness), Thickness, 0, float.MaxValue);
        if (!(AttenuationDistance > 0)) problems.Add($"AttenuationDistance is {AttenuationDistance}, where more than 0 belongs.");
        Within("AttenuationColor.X", AttenuationColor.X, 0, 1);
        Within("AttenuationColor.Y", AttenuationColor.Y, 0, 1);
        Within("AttenuationColor.Z", AttenuationColor.Z, 0, 1);
        Within(nameof(AlphaCutoff), AlphaCutoff, 0, 1);
        if (!(Emissive.X >= 0 && Emissive.Y >= 0 && Emissive.Z >= 0 && float.IsFinite(Emissive.X + Emissive.Y + Emissive.Z)))
            problems.Add($"Emissive is {Emissive}, where a light of zero or more in each channel belongs.");
        if (!float.IsFinite(NormalScale)) problems.Add($"NormalScale is {NormalScale}, where a finite number belongs.");

        foreach (var role in Enum.GetValues<PictureRole>())
        {
            var holding = Pictures.Where(picture => picture.Layout.Holds(role)).Select(picture => picture.Path).ToList();
            if (holding.Count > 1) problems.Add($"{role} is held by {string.Join(" and ", holding)}, where one picture holds a role.");
        }

        if (Sound is not null) problems.AddRange(Sound.Problems());
        if (Body is not null) problems.AddRange(Body.Problems());

        return problems;
    }
}
