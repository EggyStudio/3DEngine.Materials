using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class ClearcoatTests
{
    [Fact]
    public void The_Coats_Weight_Is_Its_Factor_Times_Fresnel_At_An_Index_Of_One_And_A_Half()
    {
        // Schlick's Fresnel from 0.04, so 0.04 head on, one at a graze and 0.07 at a cosine of a
        // half, the factor scaling it, and the sign of the cosine not mattering as the extension's
        // absolute value has it.
        Assert.Equal(Reflectance.Dielectric, SurfaceResponse.ClearcoatReflectance, 1e-6f);
        Assert.Equal(0.04f, SurfaceResponse.ClearcoatWeight(1f, 1f), 1e-6f);
        Assert.Equal(1f, SurfaceResponse.ClearcoatWeight(1f, 0f), 1e-6f);
        Assert.Equal(0.035f, SurfaceResponse.ClearcoatWeight(0.5f, 0.5f), 1e-6f);
        Assert.Equal(0.035f, SurfaceResponse.ClearcoatWeight(0.5f, -0.5f), 1e-6f);
        Assert.Equal(0f, SurfaceResponse.ClearcoatWeight(0f, 0.3f));
    }

    [Theory]
    [InlineData(0.3f, 0.9f)]
    [InlineData(0.3f, 0.4f)]
    [InlineData(0.6f, 0.9f)]
    [InlineData(0.6f, 0.4f)]
    [InlineData(1f, 0.9f)]
    [InlineData(1f, 0.4f)]
    public void The_Coats_Lobe_Integrates_To_The_Directional_Albedo_The_Share_Is_Read_From(float roughness, float nv)
    {
        // The lobe's cosine weighted integral over every light above the surface, summed by the
        // midpoint rule in the light's polar angle and azimuth with no table and no sampling, the
        // eye in the plane of azimuth zero, against the albedo read from the 33 by 33 table. The
        // lobe has no Fresnel, so this is the share of the coat's weight it returns.
        var view = new Vector3(MathF.Sqrt(1f - nv * nv), 0f, nv);
        const int Polar = 1500, Azimuth = 720;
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
                var half = Vector3.Normalize(light + view);
                ring += SurfaceResponse.ClearcoatLobe(roughness, nv, nl, half.Z);
            }

            sum += ring * nl * Math.Sin(theta) * (Math.PI / 2 / Polar) * (2 * Math.PI / Azimuth);
        }

        Assert.Equal(SurfaceResponse.DirectionalAlbedo(roughness, nv), (float)sum, 0.02f);
    }

    [Fact]
    public void The_Layers_Below_Keep_What_The_Coat_Does_Not_Take_And_The_Coat_Returns_Its_Weights_Share()
    {
        // Head on a coat of 1 over a glossy coat of roughness 0.3 takes 0.04 and returns the
        // albedo's share of it, and with no coat the layers below keep everything.
        var (below, coat) = SurfaceResponse.ClearcoatShares(1f, 0.3f, 1f);
        Assert.Equal(0.96f, below, 1e-6f);
        Assert.Equal(0.04f * SurfaceResponse.DirectionalAlbedo(0.3f, 1f), coat, 1e-6f);
        Assert.Equal((1f, 0f), SurfaceResponse.ClearcoatShares(0f, 0.3f, 0.5f));
    }

    [Fact]
    public void A_White_Surface_Under_A_Coat_Returns_No_More_Light_Than_It_Is_Given()
    {
        // The coat's weight leaves the layers below and returns at most itself, so over the grid
        // of angles and roughnesses, with a white diffuse base and a white metal, the shares of
        // both forms keep to one, and a coat added to a base never takes the base's light above
        // what the base alone kept.
        foreach (var form in Enum.GetValues<SurfaceResponse.HitForm>())
        foreach (var metallic in new[] { 0f, 1f })
        for (int i = 0; i < 8; i++)
        for (int j = 0; j < 8; j++)
        for (int k = 0; k < 4; k++)
        {
            var nv = (j + 0.5f) / 8;
            var roughness = (i + 0.5f) / 8;
            var coatRoughness = k / 3f;
            var paint = new Vector3(1f);
            var (diffuse, glossy) = SurfaceResponse.HitShares(form, paint, metallic, roughness, Reflectance.Dielectric, nv, true, 1f, coatRoughness);
            var kept = diffuse.X + glossy.X;
            Assert.InRange(kept, 0f, 1.01f);
            var (bareDiffuse, bareGlossy) = SurfaceResponse.HitShares(form, paint, metallic, roughness, Reflectance.Dielectric, nv);
            var weight = SurfaceResponse.ClearcoatWeight(1f, nv);
            Assert.True(kept <= (bareDiffuse.X + bareGlossy.X) * (1f - weight) + weight + 1e-4f);
        }
    }

    [Fact]
    public void No_Coat_Leaves_The_Shares_As_They_Were_And_A_Coat_Adds_A_White_Glossy_Share()
    {
        var paint = new Vector3(0.5f, 0.3f, 0.2f);
        var bare = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f);
        Assert.Equal(bare, SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 0f, 0.5f));

        var coated = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 1f, 0.1f);
        var (below, coat) = SurfaceResponse.ClearcoatShares(1f, 0.1f, 0.7f);
        Assert.Equal(bare.Diffuse * below, coated.Diffuse);
        Assert.Equal(bare.Glossy * below + new Vector3(coat), coated.Glossy);
    }

    [Fact]
    public void The_Factors_Are_Held_To_Zero_To_One()
    {
        Assert.Empty(new MaterialDescription { Clearcoat = 1f, ClearcoatRoughness = 1f }.Problems());
        var problems = new MaterialDescription { Clearcoat = -0.1f, ClearcoatRoughness = 2f }.Problems();
        Assert.Contains(problems, problem => problem.StartsWith("Clearcoat is -0.1"));
        Assert.Contains(problems, problem => problem.StartsWith("ClearcoatRoughness is 2"));
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { Clearcoat = 0.5f });
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { ClearcoatRoughness = 0.5f });
    }
}
