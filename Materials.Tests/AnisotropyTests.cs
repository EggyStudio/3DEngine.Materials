using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class AnisotropyTests
{
    [Fact]
    public void The_Alphas_Are_The_Isotropic_One_Across_And_That_Mixed_Toward_One_By_The_Strengths_Square_Along()
    {
        // A roughness of a half gives an alpha of 0.25, and a strength of a half mixes a quarter
        // of the way to one, so 0.25 + 0.25 * 0.75 = 0.4375.
        var (along, across) = SurfaceResponse.AnisotropicAlphas(0.5f, 0.5f);
        Assert.Equal((0.4375f, 0.25f), (along, across));
        Assert.Equal((0.25f, 0.25f), SurfaceResponse.AnisotropicAlphas(0.5f, 0f));
        Assert.Equal((1f, 0.25f), SurfaceResponse.AnisotropicAlphas(0.5f, 1f));
        // The floor lifts the across alpha as it lifts the isotropic one.
        Assert.Equal(SurfaceResponse.Alpha(0f, 0.2f), SurfaceResponse.AnisotropicAlphas(0f, 0f, 0.2f).Across);
    }

    [Fact]
    public void The_Direction_Is_The_Texels_Red_And_Green_Made_A_Unit_And_Turned_By_The_Rotation()
    {
        // The extension's default texel, red one and green a half, is along the tangent.
        Assert.Equal(Vector2.UnitX, SurfaceResponse.AnisotropicDirection(1f, 0.5f, 0f));
        // A quarter turn counter-clockwise takes the tangent to the bitangent and the bitangent to
        // minus the tangent.
        Assert.True(Vector2.Distance(Vector2.UnitY, SurfaceResponse.AnisotropicDirection(1f, 0.5f, MathF.PI / 2)) < 1e-6f);
        Assert.True(Vector2.Distance(-Vector2.UnitX, SurfaceResponse.AnisotropicDirection(0.5f, 1f, MathF.PI / 2)) < 1e-6f);
        // A texel at (1, 1) is a diagonal, which is made a unit length before it is turned.
        var diagonal = SurfaceResponse.AnisotropicDirection(1f, 1f, 0f);
        Assert.Equal(MathF.Sqrt(0.5f), diagonal.X, 1e-6f);
        Assert.Equal(MathF.Sqrt(0.5f), diagonal.Y, 1e-6f);
        // A texel of no direction, red and green both at a half, falls back to the tangent, and the
        // rotation still turns it.
        Assert.Equal(Vector2.UnitX, SurfaceResponse.AnisotropicDirection(0.5f, 0.5f, 0f));
        Assert.Equal(1f, SurfaceResponse.AnisotropicDirection(0.5f, 0.5f, 1.2f).Length(), 1e-6f);
    }

    [Fact]
    public void The_Distribution_Is_The_Extensions_Formula_At_Points_Worked_By_Hand()
    {
        // 1 / (pi at ab ((h.t)^2 / at^2 + (h.b)^2 / ab^2 + (h.n)^2)^2), here with at 0.5 and ab
        // 0.25.
        const float At = 0.5f, Ab = 0.25f;
        Assert.Equal(1f / (MathF.PI * At * Ab), SurfaceResponse.AnisotropicDistribution(Vector3.UnitZ, At, Ab), 1e-4f);
        // Along the tangent the bracket is 1 / at^2 = 4, so 1 / (pi * 0.125 * 16).
        Assert.Equal(1f / (MathF.PI * At * Ab * 16f), SurfaceResponse.AnisotropicDistribution(Vector3.UnitX, At, Ab), 1e-5f);
        // Along the bitangent the bracket is 1 / ab^2 = 16, so 1 / (pi * 0.125 * 256).
        Assert.Equal(1f / (MathF.PI * At * Ab * 256f), SurfaceResponse.AnisotropicDistribution(Vector3.UnitY, At, Ab), 1e-6f);
        // The stretched lobe falls off slower along the stretch than across it.
        var tilt = MathF.Sin(0.3f);
        var along = new Vector3(tilt, 0f, MathF.Cos(0.3f));
        var across = new Vector3(0f, tilt, MathF.Cos(0.3f));
        Assert.True(SurfaceResponse.AnisotropicDistribution(along, At, Ab) > SurfaceResponse.AnisotropicDistribution(across, At, Ab));
    }

    [Fact]
    public void With_Equal_Alphas_The_Distribution_And_Visibility_Are_The_Isotropic_Ones()
    {
        const float Alpha = 0.3f;
        foreach (var (x, y) in new[] { (0.6f, 0f), (0f, 0.6f), (0.36f, 0.48f) })
        {
            var half = new Vector3(x, y, 0.8f);
            Assert.Equal(SurfaceResponse.Distribution(0.8f, Alpha), SurfaceResponse.AnisotropicDistribution(half, Alpha, Alpha), 1e-3f);
        }

        var eye = Vector3.Normalize(new Vector3(0.5f, 0.2f, 0.6f));
        var light = Vector3.Normalize(new Vector3(-0.3f, 0.4f, 0.5f));
        Assert.Equal(SurfaceResponse.Visibility(eye.Z, light.Z, Alpha), SurfaceResponse.AnisotropicVisibility(eye, light, Alpha, Alpha), 1e-5f);
    }

    [Fact]
    public void The_Visibility_Is_Kept_Where_The_Extensions_Reference_Clamps_It()
    {
        // At a roughness of 0.3 and an eye cosine of 0.2 the visibility reaches past one over a
        // good part of the light, which the reference's clamp would cut and this does not.
        var (along, across) = SurfaceResponse.AnisotropicAlphas(0.3f, 0f);
        var eye = new Vector3(MathF.Sqrt(1f - 0.04f), 0f, 0.2f);
        var light = Vector3.Normalize(new Vector3(0.9f, 0f, 0.05f));
        Assert.True(SurfaceResponse.AnisotropicVisibility(eye, light, along, across) > 1f);
    }

    [Fact]
    public void A_Strength_Of_Zero_Is_The_Isotropic_Lobe()
    {
        var eye = Vector3.Normalize(new Vector3(0.5f, 0.2f, 0.6f));
        var light = Vector3.Normalize(new Vector3(-0.3f, 0.4f, 0.5f));
        var half = Vector3.Normalize(eye + light);
        var alpha = SurfaceResponse.Alpha(0.4f);
        Assert.Equal(
            SurfaceResponse.Distribution(half.Z, alpha) * SurfaceResponse.Visibility(eye.Z, light.Z, alpha),
            SurfaceResponse.AnisotropicLobe(0.4f, 0f, eye, light),
            1e-3f);
        Assert.Equal(0.4f, SurfaceResponse.AnisotropicRoughness(0.4f, 0f), 1e-6f);
    }

    // The lobe with a Fresnel of one, integrated over every light by the midpoint rule in the
    // light's polar angle and azimuth, with the eye at a polar cosine and an angle to the stretch.
    private static double Albedo(float roughness, float strength, float nv, float orientation)
    {
        var sin = MathF.Sqrt(1f - nv * nv);
        var eye = new Vector3(sin * MathF.Cos(orientation), sin * MathF.Sin(orientation), nv);
        const int Polar = 400, Azimuth = 360;
        double sum = 0;
        for (int i = 0; i < Polar; i++)
        {
            var theta = (i + 0.5) * Math.PI / 2 / Polar;
            var nl = (float)Math.Cos(theta);
            var ring = 0.0;
            for (int j = 0; j < Azimuth; j++)
            {
                var phi = (j + 0.5) * 2 * Math.PI / Azimuth;
                var light = new Vector3((float)(Math.Sin(theta) * Math.Cos(phi)), (float)(Math.Sin(theta) * Math.Sin(phi)), nl);
                ring += SurfaceResponse.AnisotropicLobe(roughness, strength, eye, light);
            }

            sum += ring * nl * Math.Sin(theta) * (Math.PI / 2 / Polar) * (2 * Math.PI / Azimuth);
        }

        return sum;
    }

    [Theory]
    [InlineData(0.5f, 0.9f)]
    [InlineData(0.5f, 0.2f)]
    [InlineData(0.15f, 0.5f)]
    public void The_Integral_Of_An_Isotropic_Lobe_Meets_The_Table(float roughness, float nv)
    {
        // The quadrature itself against the table the split sum reads, at no anisotropy, where
        // the lobe does not depend on the eye's orientation.
        Assert.Equal(SurfaceResponse.DirectionalAlbedo(roughness, nv), (float)Albedo(roughness, 0f, nv, 0.3f), 0.01f);
    }

    [Theory]
    [InlineData(0.15f, 1f, 0.9f)]
    [InlineData(0.3f, 1f, 0.2f)]
    [InlineData(0.3f, 0.5f, 0.5f)]
    [InlineData(0.5f, 0.75f, 0.5f)]
    [InlineData(0.5f, 1f, 0.2f)]
    [InlineData(0.8f, 0.75f, 0.9f)]
    public void The_Isotropic_Roughness_Stands_For_The_Lobes_Albedo_Averaged_Over_The_Eyes_Orientations(float roughness, float strength, float nv)
    {
        // Five orientations of the eye to the stretch, from along it to across it, the mean of the
        // lobe's albedo against the isotropic lobe's at the roughness the ambient shares use,
        // which the remarks of AnisotropicRoughness give within 0.034 everywhere.
        var albedos = new[] { 0f, MathF.PI / 8, MathF.PI / 4, 3 * MathF.PI / 8, MathF.PI / 2 }.Select(psi => Albedo(roughness, strength, nv, psi)).ToArray();
        var standing = SurfaceResponse.DirectionalAlbedo(SurfaceResponse.AnisotropicRoughness(roughness, strength), nv);
        Assert.Equal((float)albedos.Average(), standing, 0.036f);
    }

    [Fact]
    public void The_Albedo_Differs_With_The_Eyes_Orientation_Where_The_Lobe_Is_Stretched_And_A_Grazing_Eye_Reads_It_Most()
    {
        // The spread no isotropic lobe holds, 0.27 at a roughness of 0.3, a strength of one and an
        // eye cosine of 0.2, and none where the lobe is round.
        var stretched = new[] { 0f, MathF.PI / 8, MathF.PI / 4, 3 * MathF.PI / 8, MathF.PI / 2 }.Select(psi => Albedo(0.3f, 1f, 0.2f, psi)).ToArray();
        Assert.InRange(stretched.Max() - stretched.Min(), 0.2, 0.3);
        Assert.Equal(Albedo(0.3f, 0f, 0.2f, 0f), Albedo(0.3f, 0f, 0.2f, MathF.PI / 2), 1e-3);
    }

    [Fact]
    public void No_Anisotropy_Leaves_The_Shares_As_They_Were_And_An_Anisotropy_Reads_Them_At_Its_Isotropic_Roughness()
    {
        var paint = new Vector3(0.5f, 0.3f, 0.2f);
        foreach (var form in Enum.GetValues<SurfaceResponse.HitForm>())
        {
            var bare = SurfaceResponse.HitShares(form, paint, 1f, 0.4f, 0.04f, 0.7f);
            Assert.Equal(bare, SurfaceResponse.HitShares(form, paint, 1f, 0.4f, 0.04f, 0.7f, true, 0f, 0f, Vector3.Zero, 0f, 0f));

            var stretched = SurfaceResponse.HitShares(form, paint, 1f, 0.4f, 0.04f, 0.7f, true, 0f, 0f, Vector3.Zero, 0f, 0.8f);
            var stands = SurfaceResponse.HitShares(form, paint, 1f, SurfaceResponse.AnisotropicRoughness(0.4f, 0.8f), 0.04f, 0.7f);
            Assert.Equal(stands, stretched);
            Assert.NotEqual(bare, stretched);
        }
    }

    [Fact]
    public void The_Factors_Are_Held_To_Their_Ranges()
    {
        Assert.Empty(new MaterialDescription { AnisotropyStrength = 1f, AnisotropyRotation = -3f }.Problems());
        Assert.Contains(new MaterialDescription { AnisotropyStrength = 1.5f }.Problems(), problem => problem.StartsWith("AnisotropyStrength is 1.5"));
        Assert.Contains(new MaterialDescription { AnisotropyRotation = float.NaN }.Problems(), problem => problem.StartsWith("AnisotropyRotation is"));
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { AnisotropyStrength = 0.5f });
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { AnisotropyRotation = 0.5f });
    }
}
