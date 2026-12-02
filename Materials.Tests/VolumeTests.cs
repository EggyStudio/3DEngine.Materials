using System.Numerics;
using Xunit;

namespace Materials.Tests;

public class VolumeTests
{
    [Fact]
    public void White_Light_Turns_Into_The_Attenuation_Color_At_The_Attenuation_Distance()
    {
        // The extension's own definition of the two parameters, so it holds for any distance.
        var color = new Vector3(0.8f, 0.4f, 0.1f);
        foreach (var distance in new[] { 0.01f, 1f, 37f })
        {
            var through = SurfaceResponse.VolumeTransmittance(distance, color, distance);
            Assert.Equal(color.X, through.X, 1e-6f);
            Assert.Equal(color.Y, through.Y, 1e-6f);
            Assert.Equal(color.Z, through.Z, 1e-6f);
        }
    }

    [Fact]
    public void The_Coefficient_Is_Minus_The_Logarithm_Of_The_Color_Over_The_Distance()
    {
        // ln 2 over 2 for a color of 0.5 at 2 meters, worked by hand, and a color of one absorbs
        // nothing.
        var sigma = SurfaceResponse.AttenuationCoefficient(new Vector3(0.5f, 1f, 0.25f), 2f);
        Assert.Equal(0.34657359f, sigma.X, 1e-6f);
        Assert.Equal(0f, sigma.Y);
        Assert.Equal(0.69314718f, sigma.Z, 1e-6f);
    }

    [Fact]
    public void Paths_Add_As_Their_Transmittances_Multiply()
    {
        // Beer's law is an exponential in the length, so two slabs pass the product of what each
        // passes, and half the distance gives the square root of the color.
        var color = new Vector3(0.9f, 0.5f, 0.2f);
        var whole = SurfaceResponse.VolumeTransmittance(0.7f, color, 1.3f);
        var parts = SurfaceResponse.VolumeTransmittance(0.2f, color, 1.3f) * SurfaceResponse.VolumeTransmittance(0.5f, color, 1.3f);
        Assert.Equal(whole.X, parts.X, 1e-6f);
        Assert.Equal(whole.Y, parts.Y, 1e-6f);
        Assert.Equal(whole.Z, parts.Z, 1e-6f);
        var half = SurfaceResponse.VolumeTransmittance(0.5f, color, 1f);
        Assert.Equal(MathF.Sqrt(color.Y), half.Y, 1e-6f);
    }

    [Fact]
    public void A_Thin_Wall_Or_A_Clear_Medium_Passes_All_The_Light()
    {
        var color = new Vector3(0.2f, 0f, 0.7f);
        Assert.Equal(Vector3.One, SurfaceResponse.VolumeTransmittance(0f, color, 1f));
        Assert.Equal(Vector3.One, SurfaceResponse.VolumeTransmittance(3f, color, float.PositiveInfinity));
        Assert.Equal(Vector3.One, SurfaceResponse.VolumeTransmittance(3f, Vector3.One, 2f));
        Assert.Equal(Vector3.Zero, SurfaceResponse.AttenuationCoefficient(color, float.PositiveInfinity));
    }

    [Fact]
    public void A_Channel_Of_Zero_Absorbs_All_Of_Its_Light_Once_There_Is_A_Path()
    {
        var through = SurfaceResponse.VolumeTransmittance(0.001f, new Vector3(0f, 1f, 0.5f), 10f);
        Assert.Equal(0f, through.X);
        Assert.Equal(1f, through.Y);
        Assert.True(through.Z is > 0.99f and < 1f);
        Assert.True(float.IsPositiveInfinity(SurfaceResponse.AttenuationCoefficient(new Vector3(0f, 1f, 1f), 1f).X));
    }

    [Theory]
    [InlineData(0.5f, 2f, 0.9f)]
    [InlineData(0.25f, 0.4f, 1.1f)]
    [InlineData(0.9f, 5f, 3f)]
    public void The_Transmittance_Is_The_Chance_A_Free_Flight_Outlasts_The_Path(float color, float distance, float thickness)
    {
        // The medium takes a photon at a rate sigma a meter, so how far it flies is exponentially
        // distributed with the density sigma e^(-sigma s), and the share still flying at the
        // thickness is that density's integral beyond it, summed here by the midpoint rule, which
        // reaches the number without the transmittance's own power of the color.
        var sigma = (double)SurfaceResponse.AttenuationCoefficient(new Vector3(color), distance).X;
        const int Steps = 200000;
        var reach = 60.0 / sigma;
        double survived = 0;
        for (int i = 0; i < Steps; i++)
        {
            var s = thickness + (i + 0.5) * reach / Steps;
            survived += sigma * Math.Exp(-sigma * s) * (reach / Steps);
        }

        Assert.Equal(survived, SurfaceResponse.VolumeTransmittance(thickness, new Vector3(color), distance).X, 1e-4);
    }

    [Fact]
    public void A_Spheres_Chords_Fall_To_The_Rim_As_The_Light_Through_Them_Rises()
    {
        // Across a sphere of radius 0.5 m the path along the view is the chord, longest through the
        // middle, so the middle is the darkest and the rim lets the most through.
        var color = new Vector3(0.3f, 0.6f, 0.9f);
        var last = new Vector3(-1f);
        for (int i = 0; i <= 10; i++)
        {
            var offset = 0.5f * i / 10f;
            var chord = 2f * MathF.Sqrt(0.25f - offset * offset);
            var through = SurfaceResponse.VolumeTransmittance(chord, color, 0.5f);
            Assert.True(through.X >= last.X && through.Y >= last.Y && through.Z >= last.Z);
            last = through;
        }

        Assert.Equal(Vector3.One, last);
    }

    [Fact]
    public void A_Description_Refuses_A_Medium_It_Cannot_Hold()
    {
        Assert.Empty(new MaterialDescription().Problems());
        Assert.Empty(new MaterialDescription { Thickness = 2f, AttenuationDistance = 0.1f, AttenuationColor = new Vector3(1f, 0.5f, 0f) }.Problems());
        Assert.Contains("Thickness is -1", Assert.Single(new MaterialDescription { Thickness = -1f }.Problems()));
        Assert.Contains("AttenuationDistance is 0", Assert.Single(new MaterialDescription { AttenuationDistance = 0f }.Problems()));
        Assert.Contains("AttenuationDistance is -2", Assert.Single(new MaterialDescription { AttenuationDistance = -2f }.Problems()));
        Assert.Single(new MaterialDescription { AttenuationDistance = float.NaN }.Problems());
        Assert.Contains("AttenuationColor.Y is 1.5", Assert.Single(new MaterialDescription { AttenuationColor = new Vector3(1f, 1.5f, 1f) }.Problems()));
    }

    [Fact]
    public void The_Medium_Is_Part_Of_What_Makes_Two_Descriptions_Alike()
    {
        var medium = new MaterialDescription { Thickness = 1f, AttenuationDistance = 2f, AttenuationColor = new Vector3(0.5f) };
        Assert.Equal(medium, medium with { });
        Assert.NotEqual(medium, medium with { Thickness = 2f });
        Assert.NotEqual(medium, medium with { AttenuationDistance = 3f });
        Assert.NotEqual(medium, medium with { AttenuationColor = new Vector3(0.4f) });
        Assert.NotEqual(medium.GetHashCode(), (medium with { AttenuationDistance = 3f }).GetHashCode());
    }
}
