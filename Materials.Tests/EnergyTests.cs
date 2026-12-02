using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class EnergyTests
{
    // The light a lobe sends back to the eye in a furnace, the lobe's value times the cosine to
    // the light summed over the hemisphere by the midpoint rule, 256 cosines by 512 turns. The
    // arguments are the cosines of the light to the normal and the half way to the normal, and
    // of the light to the half way.
    private static double Furnace(float nv, Func<float, float, float, float> lobe)
    {
        var v = new Vector3(MathF.Sqrt(1 - nv * nv), 0, nv);
        const int cosines = 256, turns = 512;
        double sum = 0;
        for (var i = 0; i < cosines; i++)
        for (var j = 0; j < turns; j++)
        {
            float nl = (i + 0.5f) / cosines, phi = 2 * MathF.PI * (j + 0.5f) / turns, s = MathF.Sqrt(1 - nl * nl);
            var l = new Vector3(s * MathF.Cos(phi), s * MathF.Sin(phi), nl);
            var h = Vector3.Normalize(v + l);
            sum += lobe(nl, h.Z, Vector3.Dot(l, h)) * nl;
        }

        return sum * 2 * Math.PI / (turns * cosines);
    }

    private static double Specular(float roughness, float nv, float f0)
    {
        var alpha = SurfaceResponse.Alpha(roughness);
        return Furnace(nv, (nl, nh, lh) =>
            SurfaceResponse.Distribution(nh, alpha) * SurfaceResponse.Visibility(nv, nl, alpha) * SurfaceResponse.Fresnel(f0, 1f, lh));
    }

    [Fact]
    public void Lambert_Keeps_Exactly_What_It_Is_Given()
    {
        foreach (var nv in new[] { 0.1f, 0.5f, 1f })
            Assert.Equal(1.0, Furnace(nv, (_, _, _) => SurfaceResponse.Lambert()), 3e-3);
    }

    [Fact]
    public void Burley_Gives_Back_More_Than_It_Is_Given_At_A_High_Roughness_And_Less_At_A_Low_One_Slanted()
    {
        // Burley's term is not held to one, as Disney's note says, and the sum of it over the
        // hemisphere is 0.69 at a roughness of 0.1 and a cosine of a tenth, and 1.38 at one, read
        // here so a change to the term shows. It is not renormalized, so a surface of it adds or
        // loses a few percent to a third by the angle where the light is a furnace.
        (float Roughness, float Nv, double Albedo)[] held =
        [
            (0.1f, 0.1f, 0.6945), (0.1f, 0.5f, 0.9619), (0.1f, 1f, 0.9768),
            (1f, 0.1f, 1.3801), (1f, 0.5f, 1.0569), (1f, 1f, 1.0357),
        ];
        foreach (var (roughness, nv, albedo) in held)
        {
            var alpha = SurfaceResponse.Alpha(roughness);
            Assert.Equal(albedo, Furnace(nv, (nl, _, lh) => SurfaceResponse.Burley(alpha, nv, nl, lh)), 5e-3);
        }
    }

    [Fact]
    public void The_Specular_Lobe_Loses_Light_As_The_Table_Says_It_Does()
    {
        // The lobe at a Fresnel of one summed over the hemisphere, from a roughness of 0.4 where
        // the grid reads GGX's peak, against the table of the importance sampled integral, 0.916
        // head on at a roughness of a half and 0.307 at one, and against the 16384 points of the
        // integral itself.
        foreach (var roughness in new[] { 0.4f, 0.5f, 0.75f, 1f })
        foreach (var nv in new[] { 0.2f, 0.5f, 1f })
        {
            var summed = Specular(roughness, nv, 1f);
            var (scale, bias) = SurfaceResponse.SplitSumIntegrated(roughness, nv, 16384);
            Assert.Equal(scale + bias, summed, 6e-3);
            Assert.Equal(summed, SurfaceResponse.DirectionalAlbedo(roughness, nv), 1.5e-2);
        }

        Assert.Equal(0.9163f, SurfaceResponse.DirectionalAlbedo(0.5f, 1f), 3e-3f);
        Assert.Equal(0.3073f, SurfaceResponse.DirectionalAlbedo(1f, 1f), 3e-3f);
    }

    [Fact]
    public void The_Table_Is_The_Integral_At_Its_Nodes_And_Stays_Between_Them_Within_A_Percent()
    {
        var (scale, bias) = SurfaceResponse.SplitSumIntegrated(0.5f, 0.5f);
        Assert.Equal(scale + bias, SurfaceResponse.DirectionalAlbedo(0.5f, 0.5f), 1e-5f);
        for (var i = 0; i < 24; i++)
        for (var j = 0; j < 24; j++)
        {
            float roughness = 0.1f + 0.9f * (i + 0.37f) / 24, nv = 0.05f + 0.95f * (j + 0.61f) / 24;
            var (s, b) = SurfaceResponse.SplitSumIntegrated(roughness, nv, 1024);
            Assert.Equal(s + b, SurfaceResponse.DirectionalAlbedo(roughness, nv), 1.5e-2f);
        }
    }

    [Fact]
    public void Compensation_Returns_A_White_Surface_To_One_And_A_Darker_One_Part_Of_The_Way()
    {
        // The compensated albedo is the lobe's summed with its Fresnel of the reflectance, times
        // the compensation. A reflectance of one is held at one to the sum's error, a darker one
        // rises with the reflectance and does not pass one, and its loss is smaller than the
        // lobe's without it, at the roughnesses where the loss is a few percent and over.
        foreach (var roughness in new[] { 0.5f, 0.75f, 1f })
        foreach (var nv in new[] { 0.2f, 0.5f, 1f })
        {
            var before = 0.0;
            foreach (var f0 in new[] { 0.04f, 0.2f, 0.5f, 0.9f, 1f })
            {
                var plain = Specular(roughness, nv, f0);
                var kept = plain * SurfaceResponse.EnergyCompensation(new Vector3(f0), roughness, nv).X;
                Assert.InRange(kept, before, 1.015);
                Assert.True(kept >= plain);
                before = kept;
                if (f0 == 1f) Assert.Equal(1.0, kept, 1.5e-2);
            }
        }
    }

    [Fact]
    public void Compensation_Is_One_Where_The_Lobe_Loses_Nothing_Or_The_Surface_Reflects_Nothing()
    {
        Assert.Equal(Vector3.One, SurfaceResponse.EnergyCompensation(Vector3.Zero, 0.8f, 0.4f));
        var smooth = SurfaceResponse.EnergyCompensation(new Vector3(0.9f), 0.1f, 0.5f);
        Assert.Equal(1f, smooth.X, 1e-3f);
    }

    [Fact]
    public void The_Hit_Shares_Keep_A_White_Metal_At_One_By_Default_And_Are_As_They_Stood_When_Off()
    {
        var white = Vector3.One;
        foreach (var form in new[] { SurfaceResponse.HitForm.Lobe, SurfaceResponse.HitForm.SplitSum })
        foreach (var roughness in new[] { 0.5f, 0.75f, 1f })
        {
            var plain = SurfaceResponse.HitShares(form, white, 1f, roughness, 0.04f, 0.8f, multipleScattering: false);
            var kept = SurfaceResponse.HitShares(form, white, 1f, roughness, 0.04f, 0.8f);
            Assert.Equal(kept, SurfaceResponse.HitShares(form, white, 1f, roughness, 0.04f, 0.8f, multipleScattering: true));
            Assert.Equal(1f, kept.Glossy.X, 5e-3f);
            Assert.True(kept.Glossy.X > plain.Glossy.X || roughness == 0.5f);
        }
    }

    [Fact]
    public void The_Compensation_Adds_What_The_Furnace_Says_Head_On_And_Grazing()
    {
        // A white surface's factor is one over what the lobe keeps, 1.09, 1.59 and 3.25 head on at
        // a roughness of 0.5, 0.75 and 1, and 1.11, 1.18 and 1.32 at a cosine of a tenth, as the
        // table gives them.
        float[] roughness = [0.5f, 0.75f, 1f];
        float[] headOn = [1.091f, 1.594f, 3.254f];
        float[] grazing = [1.110f, 1.182f, 1.323f];
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(headOn[i], SurfaceResponse.EnergyCompensation(Vector3.One, roughness[i], 1f).X, 5e-3f);
            Assert.Equal(grazing[i], SurfaceResponse.EnergyCompensation(Vector3.One, roughness[i], 0.1f).X, 5e-3f);
        }
    }
}
