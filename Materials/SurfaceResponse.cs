using System.Numerics;

namespace Materials;

/// <summary>
/// How a lit surface sends its light back, the terms of a microfacet response and the two forms a
/// probe's ray takes it in where it meets a surface, written down as they stand until a room read
/// against its traced reference chooses between them.
/// </summary>
/// <remarks>
/// <para>
/// Every function gives a term in radiometric form, the diffuse term the albedo over pi, so an
/// engine whose lights are given as the light a white diffuse surface returns multiplies them by pi
/// or divides these by it. Roughness is glTF's perceptual roughness, whose square is the alpha the
/// distribution and the visibility take.
/// </para>
/// <para>
/// A dielectric's reflectance at normal incidence is the material's,
/// <see cref="MaterialDescription.Reflectance"/>, in <see cref="F0"/>, the form any shading model
/// reads. <see cref="HitForm.Lobe"/> holds it at <see cref="Reflectance.Dielectric"/> for every
/// material, the one value both forms agree on.
/// </para>
/// </remarks>
public static class SurfaceResponse
{
    /// <summary>The two forms of a probe's hit, the choice each engine sets.</summary>
    public enum HitForm
    {
        /// <summary>
        /// A dielectric's reflectance held at 0.04 whatever the material, a lamp reflected by the
        /// GGX lobe and diffused by Lambert's term times one less the Fresnel, the light from all
        /// around reflected by the split sum's share held to one and diffused by one less it.
        /// </summary>
        Lobe,

        /// <summary>
        /// A dielectric's reflectance the material's, a lamp and the light from all around both
        /// reflected by the split sum's share and diffused by one less it, held to zero.
        /// </summary>
        SplitSum,
    }

    /// <summary>
    /// The least perceptual roughness a response computed in single precision takes, 0.045, as
    /// Filament's material model holds it, a smaller one's distribution passing what the precision
    /// keeps.
    /// </summary>
    public const float LeastRoughnessFullPrecision = 0.045f;

    /// <summary>
    /// The least perceptual roughness a response computed in half precision takes, 0.089, as
    /// Filament's material model holds it.
    /// </summary>
    public const float LeastRoughnessHalfPrecision = 0.089f;

    /// <summary>The alpha of a perceptual roughness, held to a floor and squared.</summary>
    /// <param name="roughness">glTF's perceptual roughness.</param>
    /// <param name="floor">
    /// The least roughness the response takes, <see cref="LeastRoughnessFullPrecision"/> or
    /// <see cref="LeastRoughnessHalfPrecision"/> by the precision it is computed in.
    /// </param>
    public static float Alpha(float roughness, float floor = 0f)
    {
        var held = Math.Clamp(roughness, floor, 1f);
        return held * held;
    }

    /// <summary>
    /// GGX's distribution of microfacet normals at the half way's cosine to the normal.
    /// </summary>
    /// <param name="nh">The cosine between the normal and the half way.</param>
    /// <param name="alpha">The alpha, a perceptual roughness squared.</param>
    public static float Distribution(float nh, float alpha)
    {
        var a2 = alpha * alpha;
        var d = nh * nh * (a2 - 1f) + 1f;
        return a2 / (MathF.PI * d * d);
    }

    /// <summary>Smith's height-correlated visibility, G over 4 nl nv.</summary>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the normal and the way to the light.</param>
    /// <param name="alpha">The alpha, a perceptual roughness squared.</param>
    public static float Visibility(float nv, float nl, float alpha)
    {
        var a2 = alpha * alpha;
        return 0.5f / (nl * MathF.Sqrt(nv * nv * (1f - a2) + a2) + nv * MathF.Sqrt(nl * nl * (1f - a2) + a2));
    }

    /// <summary>Schlick's Fresnel, from a reflectance head on to one at a grazing angle.</summary>
    /// <param name="f0">The reflectance at normal incidence.</param>
    /// <param name="f90">The reflectance at a grazing angle, one for most surfaces.</param>
    /// <param name="vh">The cosine between the way to the eye and the half way.</param>
    public static float Fresnel(float f0, float f90, float vh) => f0 + (f90 - f0) * MathF.Pow(1f - Math.Clamp(vh, 0f, 1f), 5f);

    /// <summary>Schlick's Fresnel for a reflectance of each channel.</summary>
    /// <param name="f0">The reflectance at normal incidence of each channel.</param>
    /// <param name="f90">The reflectance at a grazing angle.</param>
    /// <param name="vh">The cosine between the way to the eye and the half way.</param>
    public static Vector3 Fresnel(Vector3 f0, float f90, float vh) =>
        new(Fresnel(f0.X, f90, vh), Fresnel(f0.Y, f90, vh), Fresnel(f0.Z, f90, vh));

    /// <summary>Lambert's diffuse term, one over pi.</summary>
    public static float Lambert() => 1f / MathF.PI;

    /// <summary>
    /// Burley's diffuse term, which darkens a smooth surface's edges and lightens a rough one's.
    /// </summary>
    /// <param name="alpha">The alpha, a perceptual roughness squared.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the normal and the way to the light.</param>
    /// <param name="lh">The cosine between the way to the light and the half way.</param>
    public static float Burley(float alpha, float nv, float nl, float lh)
    {
        var f90 = 0.5f + 2f * alpha * lh * lh;
        return Fresnel(1f, f90, nl) * Fresnel(1f, f90, nv) / MathF.PI;
    }

    /// <summary>
    /// The reflectance at normal incidence of a surface, the dielectric's reflectance moved toward
    /// the base color by how metal it is.
    /// </summary>
    /// <param name="baseColor">The base color in linear numbers.</param>
    /// <param name="metallic">How metal the surface is.</param>
    /// <param name="reflectance">The dielectric's reflectance at normal incidence.</param>
    public static Vector3 F0(Vector3 baseColor, float metallic, float reflectance) =>
        Vector3.Lerp(new Vector3(reflectance), baseColor, metallic);

    /// <summary>
    /// Karis's fit of the split sum, the scale on a reflectance and the bias added to it that give
    /// the share of the light from all around a surface reflects toward the eye.
    /// </summary>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static (float Scale, float Bias) SplitSum(float roughness, float nv)
    {
        Vector4 r = roughness * new Vector4(-1f, -0.0275f, -0.572f, 0.022f) + new Vector4(1f, 0.0425f, 1.04f, -0.04f);
        var a004 = MathF.Min(r.X * r.X, MathF.Pow(2f, -9.28f * nv)) * r.X + r.Y;
        return (-1.04f * a004 + r.Z, 1.04f * a004 + r.W);
    }

    /// <summary>
    /// The split sum integrated by importance sampling GGX, the scale and the bias of
    /// <see cref="SplitSum"/> without a fit, for a table an engine samples.
    /// </summary>
    /// <remarks>
    /// Its signature and its 1024 points where none are given are held, since a table of the split
    /// sum kept elsewhere is held to what it gives, and a change to either changes that table.
    /// </remarks>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="samples">How many half ways are drawn, Hammersley's points.</param>
    public static (float Scale, float Bias) SplitSumIntegrated(float roughness, float nv, int samples = 1024)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(samples, 1);
        var a2 = Alpha(roughness) * Alpha(roughness);
        var v = new Vector3(MathF.Sqrt(MathF.Max(0, 1 - nv * nv)), 0, nv);
        float scale = 0, bias = 0;
        for (var i = 0; i < samples; i++)
        {
            var (u1, u2) = ((i + 0.5f) / samples, Reversed((uint)i) / 4294967296f);
            var phi = 2 * MathF.PI * u1;
            var cosTheta = MathF.Sqrt((1 - u2) / (1 + (a2 - 1) * u2));
            var sinTheta = MathF.Sqrt(MathF.Max(0, 1 - cosTheta * cosTheta));
            var h = new Vector3(sinTheta * MathF.Cos(phi), sinTheta * MathF.Sin(phi), cosTheta);
            var vh = Vector3.Dot(v, h);
            var l = 2 * vh * h - v;
            if (l.Z <= 0 || vh <= 0) continue;
            var weight = Visibility(nv, l.Z, Alpha(roughness)) * 4 * l.Z * vh / h.Z;
            var fresnel = MathF.Pow(1 - vh, 5);
            scale += (1 - fresnel) * weight;
            bias += fresnel * weight;
        }

        return (scale / samples, bias / samples);
    }

    /// <summary>
    /// The share of the light a white specular lobe, its Fresnel held at one, sends back to the
    /// eye, the part of the light it is given that the lobe keeps.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The lobe is a single bounce, so the light a microfacet masks or shadows is lost, and what
    /// is lost is the lobe's furnace loss, one less this. Head on it is under 1% to a roughness
    /// of 0.3, 3% at 0.4, 8% at 0.5, 37% at 0.75 and 69% at one, and it differs with the angle,
    /// 14% at 0.5 and a cosine of a half. It is read from the table
    /// <see cref="SplitSumIntegrated"/> fills at 1024 points, since Karis's fit,
    /// <see cref="SplitSum"/>, has a scale and a bias that sum to the same share at every angle
    /// and so is no measure of it. The table is 33 by 33, held at a roughness of 0.045 and over
    /// and an angle of 0.005 and over, and read by bilinear interpolation.
    /// </para>
    /// </remarks>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static float DirectionalAlbedo(float roughness, float nv)
    {
        var (scale, bias) = Tabulated(roughness, nv);
        return scale + bias;
    }

    /// <summary>
    /// The factor that gives back the light a single bounce lobe loses to masking, by the
    /// multiple scattering Turquin gives, which a reflectance of one returns in full and a darker
    /// one in part.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is one plus the reflectance times what the lobe loses over what it keeps,
    /// <c>1 + f0 (1 / E - 1)</c> with E the <see cref="DirectionalAlbedo"/>, as Filament's material
    /// model applies it, a form that holds the albedo of a white surface at one and puts back less
    /// the darker the surface is, since a dark surface absorbs most of the light that reaches it a
    /// second time. Multiplied into the specular, the albedo of a reflectance of one is
    /// <see cref="DirectionalAlbedo"/> over itself, and of a lower one rises with the reflectance
    /// and stays at one or below, to the table's accuracy of a percent.
    /// </para>
    /// <para>
    /// It was not read against a random walk through the microfacets, as Heitz's multiple
    /// scattering gives it, only against the loss the lobe has, so the light it gives back is the
    /// right amount by the furnace and not the right shape by the angle.
    /// </para>
    /// </remarks>
    /// <param name="f0">The reflectance at normal incidence of each channel.</param>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static Vector3 EnergyCompensation(Vector3 f0, float roughness, float nv) =>
        Vector3.One + f0 * (1f / MathF.Max(DirectionalAlbedo(roughness, nv), 1e-4f) - 1f);

    /// <summary>
    /// The reflectance at normal incidence of a clear coat, that of a dielectric of index 1.5,
    /// which <c>KHR_materials_clearcoat</c> fixes rather than reading from the material.
    /// </summary>
    public const float ClearcoatReflectance = 0.04f;

    /// <summary>
    /// The share of the light that the clear coat takes from what lies under it, the coat's factor
    /// times its Fresnel, so the layers below keep one less this.
    /// </summary>
    /// <remarks>
    /// The extension mixes the material and the coat's lobe by this weight, so the base's diffuse,
    /// its specular and its emission are all multiplied by one less it. It reads the cosine at the
    /// coat's normal, the half way's for a lamp, where the Fresnel is that of the facet that
    /// reflects the light, and the way to the eye's for light from all around, where the lobe is
    /// taken whole.
    /// </remarks>
    /// <param name="clearcoat">How much of the coat covers the surface, from zero to one.</param>
    /// <param name="cosine">The cosine between the way to the eye and the half way, or the normal
    /// for light from all around.</param>
    public static float ClearcoatWeight(float clearcoat, float cosine) =>
        clearcoat * Fresnel(ClearcoatReflectance, 1f, MathF.Abs(cosine));

    /// <summary>
    /// The clear coat's specular lobe of a lamp, GGX's distribution times Smith's visibility at the
    /// coat's own roughness, with no Fresnel, which <see cref="ClearcoatWeight"/> carries.
    /// </summary>
    /// <param name="clearcoatRoughness">The coat's perceptual roughness.</param>
    /// <param name="nv">The cosine between the coat's normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the coat's normal and the way to the light.</param>
    /// <param name="nh">The cosine between the coat's normal and the half way.</param>
    /// <param name="floor">The least roughness the response takes, as in
    /// <see cref="Alpha"/>.</param>
    public static float ClearcoatLobe(float clearcoatRoughness, float nv, float nl, float nh, float floor = 0f)
    {
        var alpha = Alpha(clearcoatRoughness, floor);
        return Distribution(nh, alpha) * Visibility(nv, nl, alpha);
    }

    /// <summary>
    /// What a clear coat does to the light from all around, the share the layers below keep and the
    /// share the coat sends back whole to the eye.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The coat's lobe has no Fresnel of its own, so what it sends back of the light it takes is
    /// the lobe's integral with a Fresnel of one, which is the integrated split sum's scale and
    /// bias together, <see cref="DirectionalAlbedo"/>. The coat sends back its weight times that,
    /// and the layers below keep one less the weight, so a white surface under a coat sends back
    /// at most the light it is given, the coat's own single bounce loss aside.
    /// </para>
    /// <para>
    /// The coat's normal is the base's, since the extension's normal texture for the coat is not
    /// held, and the light the coat sends down and back up from the base, its second pass through
    /// the coat, is not followed, as the extension does not follow it.
    /// </para>
    /// </remarks>
    /// <param name="clearcoat">How much of the coat covers the surface, from zero to one.</param>
    /// <param name="clearcoatRoughness">The coat's perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static (float Below, float Coat) ClearcoatShares(float clearcoat, float clearcoatRoughness, float nv)
    {
        var weight = ClearcoatWeight(clearcoat, nv);
        return (1f - weight, weight * DirectionalAlbedo(clearcoatRoughness, nv));
    }

    /// <summary>
    /// The weights a probe's ray gives a surface it meets in a form, the diffuse color that takes
    /// the light from all around and the glossy share that takes the light along the mirror way.
    /// </summary>
    /// <remarks>
    /// <see cref="HitForm.Lobe"/> holds the share to one and weighs the diffuse by one less it, and
    /// reflects a lamp by the GGX lobe. <see cref="HitForm.SplitSum"/> weighs the diffuse by one
    /// less the share held to zero, and reflects a lamp by the diffuse and the share together.
    /// </remarks>
    /// <param name="form">The form.</param>
    /// <param name="paint">The surface's base color in linear numbers.</param>
    /// <param name="metallic">How metal it is.</param>
    /// <param name="roughness">Its perceptual roughness.</param>
    /// <param name="reflectance">Its dielectric's reflectance, which <see cref="HitForm.Lobe"/>
    /// sets aside.</param>
    /// <param name="nv">The cosine between its normal and the way back along the ray.</param>
    /// <param name="multipleScattering">Whether the glossy share is multiplied by
    /// <see cref="EnergyCompensation"/> and read from the integrated split sum, so that a white
    /// surface keeps all of the light. It is on unless given as off, which reads the weights as a
    /// single bounce, from Karis's fit with no compensation, so they can be set against it.</param>
    /// <param name="clearcoat">How much of a clear coat covers the surface, none as given by
    /// default. The coat multiplies both weights by what <see cref="ClearcoatShares"/> leaves the
    /// layers below and adds its own share to the glossy one, white.</param>
    /// <param name="clearcoatRoughness">The coat's perceptual roughness.</param>
    public static (Vector3 Diffuse, Vector3 Glossy) HitShares(HitForm form, Vector3 paint, float metallic, float roughness, float reflectance, float nv, bool multipleScattering = true, float clearcoat = 0f, float clearcoatRoughness = 0f)
    {
        var (diffuse, glossy) = BaseShares(form, paint, metallic, roughness, reflectance, nv, multipleScattering);
        if (clearcoat <= 0f) return (diffuse, glossy);
        var (below, coat) = ClearcoatShares(clearcoat, clearcoatRoughness, nv);
        return (diffuse * below, glossy * below + new Vector3(coat));
    }

    private static (Vector3 Diffuse, Vector3 Glossy) BaseShares(HitForm form, Vector3 paint, float metallic, float roughness, float reflectance, float nv, bool multipleScattering)
    {
        var (scale, bias) = multipleScattering ? Tabulated(roughness, nv) : SplitSum(roughness, nv);
        if (form == HitForm.Lobe)
        {
            var f0 = F0(paint, metallic, Reflectance.Dielectric);
            var lobe = f0 * scale + new Vector3(bias);
            if (multipleScattering) lobe *= EnergyCompensation(f0, roughness, nv);
            var share = Vector3.Clamp(lobe, Vector3.Zero, Vector3.One);
            return (paint * (1 - metallic) * (Vector3.One - share), share);
        }

        var f0Material = F0(paint, metallic, reflectance);
        var glossy = f0Material * scale + new Vector3(bias);
        if (multipleScattering) glossy *= EnergyCompensation(f0Material, roughness, nv);
        return (paint * (1 - metallic) * Vector3.Clamp(Vector3.One - glossy, Vector3.Zero, Vector3.One), glossy);
    }

    private const int TableSize = 33;
    private const float LeastTabulatedNv = 0.005f;

    // The integrated split sum on a 33 by 33 grid of roughness and angle, built on first use and
    // the same every time, since the points it draws are fixed.
    private static readonly Lazy<(float Scale, float Bias)[,]> Table = new(() =>
    {
        var table = new (float, float)[TableSize, TableSize];
        for (var i = 0; i < TableSize; i++)
        for (var j = 0; j < TableSize; j++)
            table[i, j] = SplitSumIntegrated(
                MathF.Max(i / (float)(TableSize - 1), LeastRoughnessFullPrecision),
                MathF.Max(j / (float)(TableSize - 1), LeastTabulatedNv));
        return table;
    });

    // The integrated split sum read from the table by bilinear interpolation.
    private static (float Scale, float Bias) Tabulated(float roughness, float nv)
    {
        var table = Table.Value;
        var x = Math.Clamp(roughness, 0f, 1f) * (TableSize - 1);
        var nvNodeLow = LeastTabulatedNv;
        var y = Math.Clamp(nv, nvNodeLow, 1f) * (TableSize - 1);
        var i = Math.Min((int)x, TableSize - 2);
        var j = Math.Min((int)y, TableSize - 2);
        var (fx, fy) = (x - i, y - j);
        // The first angle node sits at 0.005 and not at zero, so the first cell stretches from it.
        if (j == 0) fy = (Math.Clamp(nv, nvNodeLow, 1f) - nvNodeLow) / (1f / (TableSize - 1) - nvNodeLow);
        float Mix(Func<(float Scale, float Bias), float> pick) =>
            float.Lerp(
                float.Lerp(pick(table[i, j]), pick(table[i, j + 1]), fy),
                float.Lerp(pick(table[i + 1, j]), pick(table[i + 1, j + 1]), fy),
                fx);
        return (Mix(t => t.Scale), Mix(t => t.Bias));
    }

    // A uint's bits in the reverse order, Van der Corput's radical inverse in base 2 times 2^32.
    private static uint Reversed(uint bits)
    {
        bits = (bits << 16) | (bits >> 16);
        bits = ((bits & 0x55555555u) << 1) | ((bits & 0xAAAAAAAAu) >> 1);
        bits = ((bits & 0x33333333u) << 2) | ((bits & 0xCCCCCCCCu) >> 2);
        bits = ((bits & 0x0F0F0F0Fu) << 4) | ((bits & 0xF0F0F0F0u) >> 4);
        return ((bits & 0x00FF00FFu) << 8) | ((bits & 0xFF00FF00u) >> 8);
    }
}
