using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class SheenTests
{
    [Fact]
    public void Charlies_Distribution_Is_The_Extensions_Formula_At_Points_Worked_By_Hand()
    {
        // (2 + 1/alpha) sin^(1/alpha) / (2 pi). With alpha one and a half way cosine of 0.6 the
        // sine is 0.8, so 3 * 0.8 / 2 pi. With alpha a half the exponent is two, so
        // 4 * 0.64 / 2 pi.
        Assert.Equal(3f * 0.8f / (2f * MathF.PI), SurfaceResponse.SheenDistribution(0.6f, 1f), 1e-5f);
        Assert.Equal(4f * 0.64f / (2f * MathF.PI), SurfaceResponse.SheenDistribution(0.6f, 0.5f), 1e-5f);
        // It is greatest at the horizon and nothing along the normal, the reverse of GGX's.
        Assert.Equal(0f, SurfaceResponse.SheenDistribution(1f, 0.5f));
        Assert.True(SurfaceResponse.SheenDistribution(0.1f, 0.5f) > SurfaceResponse.SheenDistribution(0.9f, 0.5f));
    }

    [Fact]
    public void The_Visibility_Is_One_Over_Four_Times_What_The_Cosines_Leave_Of_One()
    {
        Assert.Equal(0.25f, SurfaceResponse.SheenVisibility(1f, 1f), 1e-6f);
        Assert.Equal(1f / 3f, SurfaceResponse.SheenVisibility(0.5f, 0.5f), 1e-6f);
        Assert.Equal(SurfaceResponse.SheenVisibility(0.3f, 0.8f), SurfaceResponse.SheenVisibility(0.8f, 0.3f), 1e-6f);
    }

    [Theory]
    [InlineData(0.3f, 0.9f)]
    [InlineData(0.3f, 0.4f)]
    [InlineData(0.3f, 0.1f)]
    [InlineData(0.6f, 0.9f)]
    [InlineData(0.6f, 0.4f)]
    [InlineData(0.6f, 0.1f)]
    [InlineData(1f, 0.9f)]
    [InlineData(1f, 0.4f)]
    [InlineData(1f, 0.1f)]
    public void The_Albedo_Is_The_Lobes_Cosine_Weighted_Integral_Over_Every_Light(float roughness, float nv)
    {
        // The midpoint rule in the light's polar angle and azimuth, 1500 by 720 where the table
        // takes 96 by 48 on half the azimuth, the eye in the plane of azimuth zero, against the
        // table read at the same point.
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
                ring += SurfaceResponse.SheenLobe(roughness, nv, nl, half.Z);
            }

            sum += ring * nl * Math.Sin(theta) * (Math.PI / 2 / Polar) * (2 * Math.PI / Azimuth);
        }

        Assert.Equal((float)sum, SurfaceResponse.SheenAlbedo(roughness, nv), 0.01f);
    }

    [Fact]
    public void The_Albedo_Is_Held_To_One_And_Is_Small_Head_On_At_A_Low_Roughness()
    {
        // The lobe's integral is 1.8 at the table's corner, a roughness of 0.045 and a cosine of
        // 0.005, so it is the hold that keeps the albedo to one there.
        Assert.Equal(1f, SurfaceResponse.SheenAlbedo(0.045f, 0.005f));
        // The lobe lies at the horizon at a low roughness, so a light that reaches an eye head on
        // finds almost none of it, while a grazing eye finds a good share, the sheen's look.
        for (int j = 1; j <= 20; j++)
        for (int i = 0; i <= 20; i++)
            Assert.InRange(SurfaceResponse.SheenAlbedo(i / 20f, j / 20f), 0f, 1f);

        Assert.True(SurfaceResponse.SheenAlbedo(0.1f, 1f) < 0.01f);
        Assert.True(SurfaceResponse.SheenAlbedo(0.5f, 0.1f) > 5 * SurfaceResponse.SheenAlbedo(0.5f, 1f));
    }

    [Fact]
    public void The_Base_Keeps_One_Less_The_Largest_Channel_Times_The_Albedo_And_The_Smaller_Of_Two_Angles()
    {
        var color = new Vector3(0.2f, 0.5f, 0.3f);
        Assert.Equal(1f - 0.5f * SurfaceResponse.SheenAlbedo(0.6f, 0.7f), SurfaceResponse.SheenScaling(color, 0.6f, 0.7f), 1e-6f);
        Assert.Equal(1f, SurfaceResponse.SheenScaling(Vector3.Zero, 0.6f, 0.7f));
        var both = SurfaceResponse.SheenScaling(color, 0.6f, 0.7f, 0.2f);
        Assert.Equal(Math.Min(SurfaceResponse.SheenScaling(color, 0.6f, 0.7f), SurfaceResponse.SheenScaling(color, 0.6f, 0.2f)), both);
    }

    [Fact]
    public void A_White_Surface_Under_A_Sheen_Returns_No_More_Light_Than_It_Is_Given()
    {
        // The sheen's color of at most one takes from the base what it sends back, so the shares of
        // a white diffuse base and a white metal keep to one over the grid of angles and
        // roughnesses, in both forms, under a coat as well.
        foreach (var form in Enum.GetValues<SurfaceResponse.HitForm>())
        foreach (var metallic in new[] { 0f, 1f })
        for (int i = 0; i < 8; i++)
        for (int j = 0; j < 8; j++)
        for (int k = 0; k < 4; k++)
        foreach (var coat in new[] { 0f, 1f })
        {
            var (diffuse, glossy) = SurfaceResponse.HitShares(form, new Vector3(1f), metallic, (i + 0.5f) / 8, Reflectance.Dielectric, (j + 0.5f) / 8, true, coat, 0.2f, new Vector3(1f), k / 3f);
            Assert.InRange(diffuse.X + glossy.X, 0f, 1.01f);
        }
    }

    [Fact]
    public void No_Sheen_Leaves_The_Shares_As_They_Were_And_A_Sheen_Adds_Its_Color_Times_The_Albedo()
    {
        var paint = new Vector3(0.5f, 0.3f, 0.2f);
        var bare = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f);
        Assert.Equal(bare, SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 0f, 0f, Vector3.Zero, 0.5f));

        var color = new Vector3(0.9f, 0.4f, 0.1f);
        var sheened = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 0f, 0f, color, 0.5f);
        var kept = SurfaceResponse.SheenScaling(color, 0.5f, 0.7f);
        Assert.Equal(bare.Diffuse * kept, sheened.Diffuse);
        Assert.Equal(bare.Glossy * kept + color * SurfaceResponse.SheenAlbedo(0.5f, 0.7f), sheened.Glossy);
    }

    [Fact]
    public void A_Coat_Lies_Over_The_Sheen_And_Takes_Its_Share_Of_Both()
    {
        var paint = new Vector3(0.5f, 0.3f, 0.2f);
        var color = new Vector3(0.9f, 0.4f, 0.1f);
        var sheened = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 0f, 0f, color, 0.5f);
        var both = SurfaceResponse.HitShares(SurfaceResponse.HitForm.SplitSum, paint, 0f, 0.6f, 0.04f, 0.7f, true, 1f, 0.1f, color, 0.5f);
        var (below, coat) = SurfaceResponse.ClearcoatShares(1f, 0.1f, 0.7f);
        Assert.Equal(sheened.Diffuse * below, both.Diffuse);
        Assert.Equal(sheened.Glossy * below + new Vector3(coat), both.Glossy);
    }

    [Fact]
    public void The_Factors_Are_Held_To_Zero_To_One()
    {
        Assert.Empty(new MaterialDescription { SheenColor = Vector3.One, SheenRoughness = 1f }.Problems());
        var problems = new MaterialDescription { SheenColor = new Vector3(-0.1f, 0.5f, 1.5f), SheenRoughness = 2f }.Problems();
        Assert.Contains(problems, problem => problem.StartsWith("SheenColor.X is -0.1"));
        Assert.Contains(problems, problem => problem.StartsWith("SheenColor.Z is 1.5"));
        Assert.Contains(problems, problem => problem.StartsWith("SheenRoughness is 2"));
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { SheenColor = new Vector3(0.1f) });
        Assert.NotEqual(new MaterialDescription(), new MaterialDescription { SheenRoughness = 0.5f });
    }
}
