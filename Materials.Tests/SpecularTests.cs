using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class SpecularTests
{
    [Fact]
    public void The_Dielectric_Reflectance_Is_The_Extensions_Formula_Worked_By_Hand()
    {
        // min(0.04 * color, 1) * strength, here (0.04 * 2, 0.04 * 0.5, 0.04) * 0.5.
        var f0 = SurfaceResponse.DielectricF0(0.04f, new Vector3(2f, 0.5f, 1f), 0.5f);
        Assert.Equal(0.04f, f0.X, 1e-7f);
        Assert.Equal(0.01f, f0.Y, 1e-7f);
        Assert.Equal(0.02f, f0.Z, 1e-7f);
    }

    [Fact]
    public void The_Color_Is_Held_To_One_Before_The_Strength_Multiplies_It()
    {
        // A color of 40 on a reflectance of 0.04 reaches exactly one, and more than that is cut,
        // so a strength of 2 on top gives 2 and not 2 * 40 * 0.04 clamped afterward.
        Assert.Equal(new Vector3(2f), SurfaceResponse.DielectricF0(0.04f, new Vector3(40f), 2f));
        Assert.Equal(new Vector3(2f), SurfaceResponse.DielectricF0(0.04f, new Vector3(400f), 2f));
        Assert.Equal(1.6f, SurfaceResponse.DielectricF0(0.04f, new Vector3(20f), 2f).X, 1e-6f);
    }

    [Fact]
    public void A_Strength_Of_One_With_A_White_Color_Is_The_Reflectance_Alone()
    {
        Assert.Equal(new Vector3(0.08f), SurfaceResponse.DielectricF0(0.08f, Vector3.One, 1f));
        var paint = new Vector3(0.7f, 0.4f, 0.2f);
        foreach (var metallic in new[] { 0f, 0.3f, 1f })
            Assert.Equal(SurfaceResponse.F0(paint, metallic, 0.04f), SurfaceResponse.F0(paint, metallic, 0.04f, Vector3.One, 1f));
    }

    [Fact]
    public void A_Metal_Is_Not_Reached_By_The_Specular()
    {
        var paint = new Vector3(0.9f, 0.6f, 0.3f);
        Assert.Equal(paint, SurfaceResponse.F0(paint, 1f, 0.04f, new Vector3(0.1f, 3f, 0f), 0.2f));
        Assert.Equal(1f, SurfaceResponse.F90(1f, 0.2f));
        Assert.Equal(0.2f, SurfaceResponse.F90(0f, 0.2f));
        Assert.Equal(0.6f, SurfaceResponse.F90(0.5f, 0.2f), 1e-6f);
    }

    [Fact]
    public void A_Strength_Of_Zero_Leaves_A_Dielectric_No_Highlight()
    {
        var paint = new Vector3(0.7f, 0.4f, 0.2f);
        var (diffuse, glossy) = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.3f, 0.04f, 0.8f, true, 0f, 0f, default, 0f, 0f, 0f);
        Assert.Equal(Vector3.Zero, glossy);
        // With nothing reflected the diffuse takes all of the paint.
        Assert.Equal(paint, diffuse);
    }

    [Fact]
    public void The_Defaults_Are_The_Shares_Without_A_Specular()
    {
        var paint = new Vector3(0.7f, 0.4f, 0.2f);
        foreach (var form in new[] { SurfaceResponse.HitForm.SplitSum, SurfaceResponse.HitForm.Lobe })
        {
            var bare = SurfaceResponse.HitShares(form, paint, 0.3f, 0.5f, 0.04f, 0.6f);
            Assert.Equal(bare, SurfaceResponse.HitShares(form, paint, 0.3f, 0.5f, 0.04f, 0.6f, true, 0f, 0f, default, 0f, 0f, 1f, Vector3.One));
        }
    }

    [Fact]
    public void The_Lobe_Form_Sets_The_Specular_Aside_As_It_Does_The_Reflectance()
    {
        var paint = new Vector3(0.7f, 0.4f, 0.2f);
        var bare = SurfaceResponse.HitShares(SurfaceResponse.HitForm.Lobe, paint, 0f, 0.5f, 0.04f, 0.6f);
        Assert.Equal(bare, SurfaceResponse.HitShares(SurfaceResponse.HitForm.Lobe, paint, 0f, 0.5f, 0.04f, 0.6f, true, 0f, 0f, default, 0f, 0f, 0.2f, new Vector3(2f, 1f, 0.5f)));
    }

    [Fact]
    public void A_Strength_Over_One_Gives_A_Brighter_Highlight_And_A_Lower_Diffuse()
    {
        var paint = new Vector3(0.5f);
        var plain = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.4f, 0.04f, 0.7f);
        var strong = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.4f, 0.04f, 0.7f, true, 0f, 0f, default, 0f, 0f, 2f);
        Assert.True(strong.Glossy.X > plain.Glossy.X);
        Assert.True(strong.Diffuse.X < plain.Diffuse.X);
    }

    [Fact]
    public void The_Color_Tints_The_Highlight_Channel_By_Channel()
    {
        var (_, glossy) = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, new Vector3(0.5f), 0f, 0.4f, 0.04f, 0.7f, true, 0f, 0f, default, 0f, 0f, 1f, new Vector3(3f, 1f, 0f));
        Assert.True(glossy.X > glossy.Y);
        // A color of zero leaves only the grazing reflection, the strength's bias term, which the
        // color does not touch.
        Assert.True(glossy.Z > 0f && glossy.Z < glossy.Y);
    }

    // The lobe with the Fresnel the extension gives, integrated over every light by the midpoint
    // rule in the light's polar angle and azimuth, with the eye above the surface at a cosine.
    private static double Integral(float roughness, float nv, float f0, float f90)
    {
        var alpha = SurfaceResponse.Alpha(roughness);
        var eye = new Vector3(MathF.Sqrt(1f - nv * nv), 0f, nv);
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
                var half = Vector3.Normalize(eye + light);
                ring += SurfaceResponse.Distribution(half.Z, alpha) * SurfaceResponse.Visibility(nv, nl, alpha) * SurfaceResponse.Fresnel(f0, f90, Vector3.Dot(eye, half));
            }

            sum += ring * nl * Math.Sin(theta) * (Math.PI / 2 / Polar) * (2 * Math.PI / Azimuth);
        }

        return sum;
    }

    [Theory]
    [InlineData(0.5f, 0.8f, 0.04f, 1f)]
    [InlineData(0.5f, 0.3f, 0.02f, 0.5f)]
    [InlineData(0.3f, 0.6f, 0.04f, 0f)]
    [InlineData(0.7f, 0.2f, 0.08f, 2f)]
    public void The_Split_Sum_With_A_Grazing_Weight_Is_The_Integral_Of_The_Lobe(float roughness, float nv, float f0, float f90)
    {
        // The integral is linear in f0 and f90, so the scale multiplies f0 and the bias f90.
        var (scale, bias) = SurfaceResponse.SplitSumIntegrated(roughness, nv, 4096);
        Assert.Equal(f0 * scale + f90 * bias, (float)Integral(roughness, nv, f0, f90), 0.01f);
    }
}
