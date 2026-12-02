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
/// <see cref="MaterialDescription.Reflectance"/>, in <see cref="F0(Vector3, float, float)"/>, the
/// form any shading model reads. <see cref="HitForm.Lobe"/> holds it at
/// <see cref="Reflectance.Dielectric"/> for every material, the one value both forms agree on.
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
    /// A dielectric's reflectance at normal incidence as <c>KHR_materials_specular</c> gives it,
    /// the reflectance times the specular color held to one in each channel, times the strength.
    /// </summary>
    /// <remarks>
    /// The extension holds the product to one before the strength multiplies it, so a color over
    /// one cannot reflect more than all the light and a strength under one lowers the reflectance
    /// from there. The strength is also the reflectance at a grazing angle, <see cref="F90"/>.
    /// </remarks>
    /// <param name="reflectance">The dielectric's reflectance at normal incidence, from the index
    /// of refraction.</param>
    /// <param name="specularColor">The specular color in linear numbers, white for none.</param>
    /// <param name="specular">The specular strength, one for none.</param>
    public static Vector3 DielectricF0(float reflectance, Vector3 specularColor, float specular) =>
        Vector3.Min(new Vector3(reflectance) * specularColor, Vector3.One) * specular;

    /// <summary>
    /// The reflectance at normal incidence of a surface under <c>KHR_materials_specular</c>, the
    /// dielectric's moved toward the base color by how metal it is, which the specular does not
    /// reach.
    /// </summary>
    /// <param name="baseColor">The base color in linear numbers.</param>
    /// <param name="metallic">How metal the surface is.</param>
    /// <param name="reflectance">The dielectric's reflectance at normal incidence.</param>
    /// <param name="specularColor">The specular color in linear numbers, white for none.</param>
    /// <param name="specular">The specular strength, one for none.</param>
    public static Vector3 F0(Vector3 baseColor, float metallic, float reflectance, Vector3 specularColor, float specular) =>
        Vector3.Lerp(DielectricF0(reflectance, specularColor, specular), baseColor, metallic);

    /// <summary>
    /// The reflectance at a grazing angle of a surface under <c>KHR_materials_specular</c>, the
    /// specular strength for a dielectric and one for a metal, mixed by how metal it is.
    /// </summary>
    /// <remarks>
    /// It is the <c>f90</c> of <see cref="Fresnel(Vector3, float, float)"/> beside the
    /// four-parameter <see cref="F0(Vector3, float, float, Vector3, float)"/>, and the weight the
    /// split sum's bias takes in place of one.
    /// </remarks>
    /// <param name="metallic">How metal the surface is.</param>
    /// <param name="specular">The specular strength, one for none.</param>
    public static float F90(float metallic, float specular) => specular + (1f - specular) * metallic;

    /// <summary>
    /// How fast a medium absorbs light in each channel, per meter, from the color white light turns
    /// into at an attenuation distance, as <c>KHR_materials_volume</c> derives it.
    /// </summary>
    /// <remarks>
    /// The coefficient is minus the natural logarithm of the color over the distance, the
    /// extension's <c>-log(c) / d</c>. A channel of zero absorbs all of its light at any distance
    /// and gives infinity, and an infinite distance absorbs none and gives zero.
    /// </remarks>
    /// <param name="attenuationColor">The color white light turns into, in linear numbers from zero
    /// to one.</param>
    /// <param name="attenuationDistance">The distance it does so at, in meters.</param>
    public static Vector3 AttenuationCoefficient(Vector3 attenuationColor, float attenuationDistance)
    {
        if (float.IsPositiveInfinity(attenuationDistance)) return Vector3.Zero;
        float One(float c) => c <= 0f ? float.PositiveInfinity : -MathF.Log(c) / attenuationDistance;
        return new Vector3(One(attenuationColor.X), One(attenuationColor.Y), One(attenuationColor.Z));
    }

    /// <summary>
    /// The share of light that survives a path through a medium, Beer's law with the extension's
    /// parameters, the attenuation color raised to the path's length in attenuation distances.
    /// </summary>
    /// <remarks>
    /// The extension writes it <c>c^(x / d)</c>, which is <c>e^(-σ x)</c> for the coefficient of
    /// <see cref="AttenuationCoefficient"/>. A path of zero, a thin-walled surface's, passes all
    /// the light, and so does a medium of infinite distance. The module has no transmitting lobe,
    /// so the engine multiplies the light it lets through the surface by this, at the thickness
    /// its picture and factor give or at the distance a ray travels where it traces one, which the
    /// extension prefers over the thickness.
    /// </remarks>
    /// <param name="thickness">The path's length in meters.</param>
    /// <param name="attenuationColor">The color white light turns into, in linear numbers from zero
    /// to one.</param>
    /// <param name="attenuationDistance">The distance it does so at, in meters.</param>
    public static Vector3 VolumeTransmittance(float thickness, Vector3 attenuationColor, float attenuationDistance)
    {
        if (!(thickness > 0f) || float.IsPositiveInfinity(attenuationDistance)) return Vector3.One;
        float One(float c) => c <= 0f ? 0f : MathF.Exp(thickness / attenuationDistance * MathF.Log(c));
        return new Vector3(One(attenuationColor.X), One(attenuationColor.Y), One(attenuationColor.Z));
    }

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
    /// Charlie's distribution of a sheen's fibers at the half way's cosine to the normal, which is
    /// greatest toward a grazing half way where GGX's is greatest along the normal.
    /// </summary>
    /// <remarks>
    /// <c>KHR_materials_sheen</c> gives it as <c>(2 + 1/alpha) sin(theta)^(1/alpha) / (2 pi)</c>.
    /// Viewers that compute in half precision keep the sine's square from reaching zero, which
    /// this does not, so the two agree to what that floor changes near the normal.
    /// </remarks>
    /// <param name="nh">The cosine between the normal and the half way.</param>
    /// <param name="alpha">The alpha, a perceptual roughness squared.</param>
    public static float SheenDistribution(float nh, float alpha)
    {
        var inverse = 1f / alpha;
        var sin2 = MathF.Max(1f - nh * nh, 0f);
        return (2f + inverse) * MathF.Pow(sin2, inverse * 0.5f) / (2f * MathF.PI);
    }

    /// <summary>
    /// Neubelt and Pettineo's visibility for a sheen, one over four times what the two cosines
    /// leave out of one, which has no roughness in it.
    /// </summary>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the normal and the way to the light.</param>
    public static float SheenVisibility(float nv, float nl) =>
        Math.Clamp(1f / (4f * (nl + nv - nl * nv)), 0f, 1f);

    /// <summary>
    /// The sheen's specular lobe of a lamp, Charlie's distribution times Neubelt's visibility,
    /// with no Fresnel and no color, which the sheen's color carries.
    /// </summary>
    /// <param name="sheenRoughness">The sheen's perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the normal and the way to the light.</param>
    /// <param name="nh">The cosine between the normal and the half way.</param>
    /// <param name="floor">The least roughness the response takes, as in
    /// <see cref="Alpha"/>, which a sheen roughness of zero, glTF's default, needs since the
    /// lobe has no width there.</param>
    public static float SheenLobe(float sheenRoughness, float nv, float nl, float nh, float floor = LeastRoughnessFullPrecision) =>
        SheenDistribution(nh, Alpha(sheenRoughness, floor)) * SheenVisibility(nv, nl);

    /// <summary>
    /// The share of the light from all around the sheen's lobe sends back to the eye with a color
    /// of one, the lobe's cosine weighted integral, read from a 33 by 33 table of the lobe.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The sheen's color times this is what the sheen adds, and the base keeps one less the color's
    /// largest channel times it, which <see cref="SheenScaling(Vector3, float, float)"/> gives, so
    /// a sheen takes what it sends back from the base and never adds light. It is small at a
    /// roughness near zero, where the lobe lies at the horizon, and rises toward a grazing eye.
    /// </para>
    /// <para>
    /// The lobe is not normalized, and its integral passes one for an eye within a cosine of 0.05
    /// of the horizon at a roughness under 0.3, to 1.8 at the table's corner, so the albedo is held
    /// to one there, since a surface cannot send back more light than it is given. Everywhere else
    /// it is the integral as it stands.
    /// </para>
    /// <para>
    /// The table is summed by the midpoint rule over the light's polar angle and azimuth, since
    /// the lobe is broad enough that no sampling is wanted, held at a roughness of 0.045 and over
    /// and an angle of 0.005 and over, and read by bilinear interpolation.
    /// </para>
    /// </remarks>
    /// <param name="sheenRoughness">The sheen's perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static float SheenAlbedo(float sheenRoughness, float nv)
    {
        var table = SheenTable.Value;
        var (i, j, fx, fy) = Cell(sheenRoughness, nv);
        return MathF.Min(1f, float.Lerp(
            float.Lerp(table[i, j], table[i, j + 1], fy),
            float.Lerp(table[i + 1, j], table[i + 1, j + 1], fy),
            fx));
    }

    /// <summary>
    /// The share the base keeps under a sheen, one less the sheen color's largest channel times the
    /// sheen's albedo, as <c>KHR_materials_sheen</c> scales the base.
    /// </summary>
    /// <remarks>
    /// The extension takes the smaller of the scaling at the eye's angle and at the light's, so
    /// that the base does not brighten where the sheen's lobe is wide. For light from all around
    /// the two meet at the eye's, which the overload without a light gives.
    /// </remarks>
    /// <param name="sheenColor">The sheen's color in linear numbers.</param>
    /// <param name="sheenRoughness">The sheen's perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    /// <param name="nl">The cosine between the normal and the way to the light.</param>
    public static float SheenScaling(Vector3 sheenColor, float sheenRoughness, float nv, float nl) =>
        MathF.Min(SheenScaling(sheenColor, sheenRoughness, nv), SheenScaling(sheenColor, sheenRoughness, nl));

    /// <summary>The share the base keeps under a sheen for light from all around.</summary>
    /// <param name="sheenColor">The sheen's color in linear numbers.</param>
    /// <param name="sheenRoughness">The sheen's perceptual roughness.</param>
    /// <param name="nv">The cosine between the normal and the way to the eye.</param>
    public static float SheenScaling(Vector3 sheenColor, float sheenRoughness, float nv) =>
        1f - MathF.Max(sheenColor.X, MathF.Max(sheenColor.Y, sheenColor.Z)) * SheenAlbedo(sheenRoughness, nv);

    /// <summary>
    /// The two alphas of an anisotropic lobe, along the direction the highlight stretches and
    /// across it, as <c>KHR_materials_anisotropy</c> gives them.
    /// </summary>
    /// <remarks>
    /// The alpha across the stretch is the isotropic one, the roughness squared, and the alpha
    /// along it is that mixed toward one by the strength's square, so a strength of zero gives the
    /// isotropic lobe and a strength of one a lobe as wide as it can be along the stretch.
    /// </remarks>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="strength">How anisotropic the lobe is, from zero to one.</param>
    /// <param name="floor">The least roughness the response takes, as in
    /// <see cref="Alpha"/>.</param>
    public static (float Along, float Across) AnisotropicAlphas(float roughness, float strength, float floor = 0f)
    {
        var across = Alpha(roughness, floor);
        return (float.Lerp(across, 1f, strength * strength), across);
    }

    /// <summary>
    /// The direction an anisotropic lobe stretches along in the surface's tangent plane, from the
    /// anisotropy picture's red and green and the material's rotation, as the extension gives it.
    /// </summary>
    /// <remarks>
    /// The texel's red and green are taken from zero to one to minus one to one, the vector is made
    /// a unit length and turned counter-clockwise by the rotation from the tangent toward the
    /// bitangent. A texel that holds no direction, red and green both at a half, falls back to the
    /// tangent, which the extension's default texel also gives.
    /// </remarks>
    /// <param name="red">The picture's red, the direction's tangent part from zero for -1 to one
    /// for +1.</param>
    /// <param name="green">The picture's green, the direction's bitangent part, in the same
    /// terms.</param>
    /// <param name="rotation">The material's rotation in radians.</param>
    public static Vector2 AnisotropicDirection(float red, float green, float rotation)
    {
        var direction = new Vector2(red * 2f - 1f, green * 2f - 1f);
        direction = direction.LengthSquared() < 1e-12f ? Vector2.UnitX : Vector2.Normalize(direction);
        var (sin, cos) = MathF.SinCos(rotation);
        return new Vector2(cos * direction.X - sin * direction.Y, sin * direction.X + cos * direction.Y);
    }

    /// <summary>
    /// Burley's anisotropic GGX distribution at a half way in the surface's frame.
    /// </summary>
    /// <remarks>
    /// With the two alphas equal it is <see cref="Distribution"/>. The frame has X along the
    /// stretch, Y across it in the surface and Z along the normal.
    /// </remarks>
    /// <param name="half">The half way, a unit vector in the surface's frame.</param>
    /// <param name="alphaAlong">The alpha along the stretch.</param>
    /// <param name="alphaAcross">The alpha across it.</param>
    public static float AnisotropicDistribution(Vector3 half, float alphaAlong, float alphaAcross)
    {
        var a2 = alphaAlong * alphaAcross;
        var f = new Vector3(alphaAcross * half.X, alphaAlong * half.Y, a2 * half.Z);
        var w2 = a2 / Vector3.Dot(f, f);
        return a2 * w2 * w2 / MathF.PI;
    }

    /// <summary>
    /// Smith's height-correlated visibility for the anisotropic lobe, G over 4 nl nv, with the
    /// vectors in the surface's frame.
    /// </summary>
    /// <remarks>
    /// The extension's reference code clamps this to between zero and one, and this does not. The
    /// clamp cuts the lobe hard near a grazing eye, where the albedo at a roughness of 0.3 and an
    /// eye cosine of 0.2 falls to 0.25 against the isotropic lobe's 0.915, so that a strength of
    /// zero would no longer give <see cref="Visibility"/> and the lobe's integral would no longer
    /// meet the table <see cref="DirectionalAlbedo"/> reads. Without it a strength of zero is the
    /// isotropic lobe exactly, and the clamp's only effect, a cap on the visibility where both
    /// cosines are near zero, is lost.
    /// </remarks>
    /// <param name="eye">The way to the eye, a unit vector in the surface's frame.</param>
    /// <param name="light">The way to the light, a unit vector in the same frame.</param>
    /// <param name="alphaAlong">The alpha along the stretch.</param>
    /// <param name="alphaAcross">The alpha across it.</param>
    public static float AnisotropicVisibility(Vector3 eye, Vector3 light, float alphaAlong, float alphaAcross)
    {
        var masking = light.Z * new Vector3(alphaAlong * eye.X, alphaAcross * eye.Y, eye.Z).Length();
        var shadowing = eye.Z * new Vector3(alphaAlong * light.X, alphaAcross * light.Y, light.Z).Length();
        return 0.5f / (masking + shadowing);
    }

    /// <summary>
    /// The anisotropic specular lobe of a lamp, the distribution times the visibility with no
    /// Fresnel, in the surface's frame.
    /// </summary>
    /// <param name="roughness">The perceptual roughness.</param>
    /// <param name="strength">How anisotropic the lobe is, from zero to one.</param>
    /// <param name="eye">The way to the eye, a unit vector with X along the stretch, Y across it in
    /// the surface and Z along the normal.</param>
    /// <param name="light">The way to the light, in the same frame.</param>
    /// <param name="floor">The least roughness the response takes, as in
    /// <see cref="Alpha"/>.</param>
    public static float AnisotropicLobe(float roughness, float strength, Vector3 eye, Vector3 light, float floor = 0f)
    {
        var (along, across) = AnisotropicAlphas(roughness, strength, floor);
        return AnisotropicDistribution(Vector3.Normalize(eye + light), along, across)
            * AnisotropicVisibility(eye, light, along, across);
    }

    /// <summary>
    /// The perceptual roughness of the isotropic lobe that stands for an anisotropic one where only
    /// the eye's angle is known, as light from all around is read.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is the square root of the root mean square of the two alphas, so that a strength of zero
    /// gives the roughness back and a strength of one at a roughness of zero gives 0.84, the lobe
    /// being widest along the stretch. The lobe's light from all around depends on which way the
    /// eye lies to the stretch, and an isotropic lobe has no such way, so this is the one lobe
    /// that comes nearest over the whole of them.
    /// </para>
    /// <para>
    /// It was chosen against the lobe's integral with a Fresnel of one, summed over the light at
    /// eye cosines of 0.9, 0.5 and 0.2, at roughnesses of 0.15 to one, strengths of 0.25 to one and
    /// five orientations of the eye to the stretch from along it to across it. The albedo of the
    /// isotropic lobe at this roughness is within 0.034 of the mean of the orientations everywhere,
    /// and within 0.01 for a strength of a half or under at a roughness of 0.5 or over. The
    /// roughness itself, which the extension suggests for a prefiltered environment, is off by up
    /// to 0.46, and the geometric mean of the alphas by up to 0.43, at a strength of one. What no
    /// isotropic lobe holds is the spread across the orientations, up to 0.27 at a grazing eye,
    /// which a lamp's lobe has and the share of the light from all around does not.
    /// </para>
    /// </remarks>
    /// <param name="roughness">The perceptual roughness across the stretch.</param>
    /// <param name="strength">How anisotropic the lobe is, from zero to one.</param>
    public static float AnisotropicRoughness(float roughness, float strength)
    {
        var (along, across) = AnisotropicAlphas(roughness, strength);
        return MathF.Sqrt(MathF.Sqrt((along * along + across * across) * 0.5f));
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
    /// <param name="sheenColor">The color of a sheen over the base, black as given by default. The
    /// sheen multiplies both weights by <see cref="SheenScaling(Vector3, float, float)"/> and adds
    /// its color times <see cref="SheenAlbedo"/> to the glossy share, under the coat if there
    /// is one.</param>
    /// <param name="sheenRoughness">The sheen's perceptual roughness.</param>
    /// <param name="anisotropy">How anisotropic the base's lobe is, none as given by default. The
    /// base's shares are read at <see cref="AnisotropicRoughness"/>, since light from all around
    /// has no direction along the surface to stretch the lobe by.</param>
    /// <param name="specular">The specular strength, one as given by default. It lowers the
    /// dielectric's reflectance at normal incidence and at a grazing angle as <see cref="F90"/>
    /// and the four-parameter <c>F0</c> give them, and <see cref="HitForm.Lobe"/> sets it aside
    /// with the reflectance.</param>
    /// <param name="specularColor">The specular color in linear numbers, white as given by
    /// default.</param>
    public static (Vector3 Diffuse, Vector3 Glossy) HitShares(HitForm form, Vector3 paint, float metallic, float roughness, float reflectance, float nv, bool multipleScattering = true, float clearcoat = 0f, float clearcoatRoughness = 0f, Vector3 sheenColor = default, float sheenRoughness = 0f, float anisotropy = 0f, float specular = 1f, Vector3? specularColor = null)
    {
        var (diffuse, glossy) = BaseShares(form, paint, metallic, anisotropy > 0f ? AnisotropicRoughness(roughness, anisotropy) : roughness, reflectance, nv, multipleScattering, specular, specularColor ?? Vector3.One);
        if (sheenColor != Vector3.Zero)
        {
            var kept = SheenScaling(sheenColor, sheenRoughness, nv);
            (diffuse, glossy) = (diffuse * kept, glossy * kept + sheenColor * SheenAlbedo(sheenRoughness, nv));
        }

        if (clearcoat <= 0f) return (diffuse, glossy);
        var (below, coat) = ClearcoatShares(clearcoat, clearcoatRoughness, nv);
        return (diffuse * below, glossy * below + new Vector3(coat));
    }

    private static (Vector3 Diffuse, Vector3 Glossy) BaseShares(HitForm form, Vector3 paint, float metallic, float roughness, float reflectance, float nv, bool multipleScattering, float specular, Vector3 specularColor)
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

        var f0Material = F0(paint, metallic, reflectance, specularColor, specular);
        var glossy = f0Material * scale + new Vector3(bias * F90(metallic, specular));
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

    // The sheen lobe's albedo on the same grid, summed by the midpoint rule over the light's polar
    // angle and its azimuth on one side of the eye's plane, which the other side repeats, built on
    // first use.
    private static readonly Lazy<float[,]> SheenTable = new(() =>
    {
        const int Polar = 96, Azimuth = 48;
        var table = new float[TableSize, TableSize];
        for (var i = 0; i < TableSize; i++)
        for (var j = 0; j < TableSize; j++)
        {
            var roughness = MathF.Max(i / (float)(TableSize - 1), LeastRoughnessFullPrecision);
            var nv = MathF.Max(j / (float)(TableSize - 1), LeastTabulatedNv);
            var view = new Vector3(MathF.Sqrt(MathF.Max(0f, 1f - nv * nv)), 0f, nv);
            double sum = 0;
            for (var a = 0; a < Polar; a++)
            {
                var theta = (a + 0.5) * Math.PI / 2 / Polar;
                var (sin, nl) = ((float)Math.Sin(theta), (float)Math.Cos(theta));
                var ring = 0.0;
                for (var b = 0; b < Azimuth; b++)
                {
                    var phi = (b + 0.5) * Math.PI / Azimuth;
                    var half = Vector3.Normalize(new Vector3(sin * (float)Math.Cos(phi), sin * (float)Math.Sin(phi), nl) + view);
                    ring += SheenLobe(roughness, nv, nl, half.Z);
                }

                sum += ring * nl * sin;
            }

            table[i, j] = (float)(2 * sum * (Math.PI / 2 / Polar) * (Math.PI / Azimuth));
        }

        return table;
    });

    // The integrated split sum read from the table by bilinear interpolation.
    private static (float Scale, float Bias) Tabulated(float roughness, float nv)
    {
        var table = Table.Value;
        var (i, j, fx, fy) = Cell(roughness, nv);
        float Mix(Func<(float Scale, float Bias), float> pick) =>
            float.Lerp(
                float.Lerp(pick(table[i, j]), pick(table[i, j + 1]), fy),
                float.Lerp(pick(table[i + 1, j]), pick(table[i + 1, j + 1]), fy),
                fx);
        return (Mix(t => t.Scale), Mix(t => t.Bias));
    }

    // The cell of the 33 by 33 grid a roughness and an angle fall in and where in it, for the
    // bilinear read of either table.
    private static (int I, int J, float Fx, float Fy) Cell(float roughness, float nv)
    {
        var x = Math.Clamp(roughness, 0f, 1f) * (TableSize - 1);
        var y = Math.Clamp(nv, LeastTabulatedNv, 1f) * (TableSize - 1);
        var i = Math.Min((int)x, TableSize - 2);
        var j = Math.Min((int)y, TableSize - 2);
        var (fx, fy) = (x - i, y - j);
        // The first angle node sits at 0.005 and not at zero, so the first cell stretches from it.
        if (j == 0) fy = (Math.Clamp(nv, LeastTabulatedNv, 1f) - LeastTabulatedNv) / (1f / (TableSize - 1) - LeastTabulatedNv);
        return (i, j, fx, fy);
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
