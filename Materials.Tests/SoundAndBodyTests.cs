using Xunit;

namespace Materials.Tests;

public class SoundAndBodyTests
{
    private static readonly MaterialSound Sound = new(
        new BandValues([0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f]),
        new BandValues([20f, 25f, 30f, 35f, 40f, 45f, 50f, 55f]),
        0.1f,
        0.25f);

    private static readonly MaterialBody Body = new(2300f, 0.6f, 0.2f, 3e10f);

    [Fact]
    public void The_Bands_Run_From_63_To_8000_Hertz_By_Index()
    {
        var values = new BandValues([1, 2, 3, 4, 5, 6, 7, 8]);
        Assert.Equal([63f, 125f, 250f, 500f, 1000f, 2000f, 4000f, 8000f], BandValues.Frequencies);
        for (var band = 0; band < BandValues.Count; band++) Assert.Equal(band + 1f, values[band]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public void An_Index_Outside_The_Eight_Bands_Is_Refused(int band)
    {
        var values = BandValues.Uniform(1f);
        Assert.Throws<ArgumentOutOfRangeException>(() => values[band]);
    }

    [Fact]
    public void A_Value_Of_Other_Than_Eight_Numbers_Is_Refused()
    {
        Assert.Throws<ArgumentException>(() => new BandValues([1f, 2f]));
    }

    [Fact]
    public void Values_Are_Equal_Where_Their_Eight_Numbers_Are()
    {
        var one = new BandValues([1, 2, 3, 4, 5, 6, 7, 8]);
        var same = new BandValues([1, 2, 3, 4, 5, 6, 7, 8]);
        var other = new BandValues([1, 2, 3, 4, 5, 6, 7, 9]);
        Assert.Equal(one, same);
        Assert.True(one == same);
        Assert.True(one != other);
        Assert.Equal(one.GetHashCode(), same.GetHashCode());
        Assert.Equal(default, BandValues.Uniform(0f));
    }

    [Fact]
    public void A_Value_Written_To_Its_Json_Form_And_Read_Again_Is_The_Same()
    {
        var values = new BandValues([0.008f, 0.013f, 0.1f, 1f / 3f, 12.5f, 100f, 1e-5f, 8000f]);
        Assert.Equal(values, BandValues.FromJson(values.ToJson()));
        Assert.StartsWith("[0.008, 0.013, 0.1, ", values.ToJson());
    }

    [Theory]
    [InlineData("[1, 2, 3]")]
    [InlineData("[1, 2, 3, 4, 5, 6, 7, \"x\"]")]
    [InlineData("{}")]
    [InlineData("[1, 2")]
    public void A_Json_Form_That_Is_No_Eight_Numbers_Is_Refused(string json)
    {
        Assert.Throws<InvalidDataException>(() => BandValues.FromJson(json));
    }

    [Fact]
    public void A_Material_With_Its_Sound_And_Body_Is_Written_And_Read_Again_The_Same()
    {
        var material = new MaterialDescription { Roughness = 0.5f, Sound = Sound, Body = Body };
        var text = MaterialFile.Write(material, "set/wall.material.json");
        var read = MaterialFile.Read(text, "set/wall.material.json");
        Assert.Equal(material, read);
        Assert.Equal(material.GetHashCode(), read.GetHashCode());
        Assert.Contains("\"sound\"", text);
        Assert.Contains("\"body\"", text);
    }

    [Fact]
    public void A_Material_Without_Them_Writes_Neither_And_Reads_With_Neither()
    {
        var text = MaterialFile.Write(new MaterialDescription(), "wall.material.json");
        Assert.DoesNotContain("sound", text);
        Assert.DoesNotContain("body", text);
        var read = MaterialFile.Read(text, "wall.material.json");
        Assert.Null(read.Sound);
        Assert.Null(read.Body);
    }

    [Fact]
    public void Descriptions_Differ_Where_Their_Sound_Or_Body_Does()
    {
        var plain = new MaterialDescription();
        Assert.NotEqual(plain, plain with { Sound = Sound });
        Assert.NotEqual(plain, plain with { Body = Body });
        Assert.NotEqual(plain with { Body = Body }, plain with { Body = Body with { Density = 1f } });
    }

    [Fact]
    public void A_Description_Reports_The_Rules_Its_Sound_And_Body_Break()
    {
        var material = new MaterialDescription { Sound = Sound with { Scattering = 1.5f }, Body = Body with { Bounce = -0.1f } };
        var problems = material.Problems();
        Assert.Contains(problems, problem => problem.StartsWith("Scattering is 1.5"));
        Assert.Contains(problems, problem => problem.StartsWith("Bounce is -0.1"));
    }

    [Theory]
    [InlineData(1.01f)]
    [InlineData(-0.01f)]
    [InlineData(float.NaN)]
    public void A_Share_Outside_Zero_To_One_Is_Refused(float share)
    {
        Assert.Empty(Sound.Problems().Concat(Body.Problems()));
        Assert.Contains((Sound with { Scattering = share }).Problems(), problem => problem.StartsWith("Scattering"));
        Assert.Contains((Sound with { Absorption = new BandValues([0, 0, 0, share, 0, 0, 0, 0]) }).Problems(), problem => problem.StartsWith("Absorption at 500 Hz"));
        Assert.Contains((Body with { Bounce = share }).Problems(), problem => problem.StartsWith("Bounce"));
    }

    [Fact]
    public void A_Sound_Or_Body_Out_Of_Its_Other_Ranges_Is_Refused()
    {
        Assert.Contains((Sound with { ReferenceThickness = 0f }).Problems(), problem => problem.StartsWith("ReferenceThickness"));
        Assert.Contains((Sound with { ReductionIndex = new BandValues([-1, 0, 0, 0, 0, 0, 0, 0]) }).Problems(), problem => problem.StartsWith("ReductionIndex at 63 Hz"));
        Assert.Contains((Body with { Density = 0f }).Problems(), problem => problem.StartsWith("Density"));
        Assert.Contains((Body with { Friction = -1f }).Problems(), problem => problem.StartsWith("Friction"));
        Assert.Contains((Body with { Hardness = 0f }).Problems(), problem => problem.StartsWith("Hardness"));
    }

    [Fact]
    public void A_File_Is_Refused_For_A_Sound_Or_Body_That_Is_Wrong()
    {
        const string Bands = "[0, 0, 0, 0, 0, 0, 0, 0]";
        string Wrapped(string fields) => "{\"format\": \"material/1\", \"sound\": {" + fields + "}}";
        var complete = "\"absorption\": " + Bands + ", \"reductionIndex\": " + Bands + ", \"referenceThickness\": 0.1, \"scattering\": 0.1";
        Assert.Equal(0.1f, MaterialFile.Read(Wrapped(complete), "a.material.json").Sound!.Scattering);

        var fault = Assert.Throws<InvalidDataException>(() => MaterialFile.Read(Wrapped(complete.Replace("\"scattering\": 0.1", "\"scattering\": 2")), "a.material.json"));
        Assert.Contains("Scattering is 2", fault.Message);
        fault = Assert.Throws<InvalidDataException>(() => MaterialFile.Read(Wrapped(complete.Replace(Bands, "[0, 0]")), "a.material.json"));
        Assert.Contains("the sound's absorption is no array of 8 numbers", fault.Message);
        fault = Assert.Throws<InvalidDataException>(() => MaterialFile.Read(Wrapped(complete.Replace(", \"scattering\": 0.1", "")), "a.material.json"));
        Assert.Contains("gives sound no scattering", fault.Message);
        fault = Assert.Throws<InvalidDataException>(() => MaterialFile.Read("{\"format\": \"material/1\", \"body\": {\"density\": 1}}", "a.material.json"));
        Assert.Contains("gives body no friction", fault.Message);
        fault = Assert.Throws<InvalidDataException>(() => MaterialFile.Read("{\"format\": \"material/1\", \"body\": {\"density\": 1, \"friction\": 1, \"bounce\": 0, \"hardness\": 1, \"weight\": 2}}", "a.material.json"));
        Assert.Contains("a field weight", fault.Message);
    }

    [Fact]
    public void Writing_A_Material_That_Breaks_A_Rule_Is_Refused()
    {
        Assert.Throws<ArgumentException>(() => MaterialFile.Write(new MaterialDescription { Body = Body with { Bounce = 2f } }, "a.material.json"));
    }

    // Each row's figures are those of the page named in PublishedAbsorption.Source, copied from it.
    [Fact]
    public void The_Table_Holds_Each_Row_To_The_Figures_Of_Its_Source()
    {
        (string Name, float[] Figures)[] source =
        [
            ("water or ice surface", [0.008f, 0.008f, 0.013f, 0.015f, 0.020f, 0.025f]),
            ("carpet on concrete", [0.02f, 0.06f, 0.14f, 0.37f, 0.60f, 0.65f]),
            ("concrete or tile", [0.01f, 0.01f, 0.015f, 0.02f, 0.02f, 0.02f]),
            ("glass, 1/4 inch plate, large", [0.18f, 0.06f, 0.04f, 0.03f, 0.02f, 0.02f]),
        ];
        Assert.Equal(source.Select(row => row.Name), PublishedAbsorption.Rows.Select(row => row.Name));
        foreach (var (name, figures) in source)
        {
            var row = PublishedAbsorption.Find(name)!;
            Assert.Equal(PublishedAbsorption.Source, row.Source);
            Assert.Equal(BandValues.Count, row.Absorption.Count);
            Assert.False(row.IsGiven(0));
            Assert.False(row.IsGiven(7));
            Assert.Equal(figures, row.Absorption.Skip(1).Take(6).Select(share => share!.Value));
        }
    }

    [Fact]
    public void A_Band_The_Source_Does_Not_Give_Is_Left_Not_Given_And_No_Row_Becomes_Values()
    {
        Assert.Null(PublishedAbsorption.Find("brick"));
        foreach (var row in PublishedAbsorption.Rows)
            Assert.Throws<InvalidOperationException>(() => row.ToBandValues());
        var complete = new AbsorptionRow("x", "y", [0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f]);
        Assert.Equal(new BandValues([0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f]), complete.ToBandValues());
    }

    // Each row's figures are those its Source names, as the module that asked for them read them.
    [Fact]
    public void The_Reduction_Table_Holds_Each_Wall_To_The_Figures_Of_Its_Source()
    {
        (string Name, float Thickness, float[] Figures)[] source =
        [
            ("gypsum board stud wall, 16 mm type X, 65 mm steel studs at 406 mm, no insulation", 0.097f,
                [16.0f, 11.2f, 29.4f, 42.8f, 54.5f, 37.1f, 45.5f]),
            ("concrete block wall, bare 140 mm slotted blocks, no finish", 0.14f, [32f, 28f, 39f, 47f, 55f, 59f, 56f]),
        ];
        Assert.Equal(source.Select(row => row.Name), PublishedReduction.Rows.Select(row => row.Name));
        foreach (var (name, thickness, figures) in source)
        {
            var row = PublishedReduction.Find(name)!;
            Assert.False(string.IsNullOrWhiteSpace(row.Source));
            Assert.Equal(thickness, row.Thickness);
            Assert.Equal(BandValues.Count, row.ReductionIndex.Count);
            Assert.False(row.IsGiven(7));
            Assert.Equal(figures, row.ReductionIndex.Take(7).Select(decibels => decibels!.Value));
        }
        Assert.Contains("IRC-IR-761", PublishedReduction.Rows[0].Source);
        Assert.Contains("94(5)", PublishedReduction.Rows[1].Source);
    }

    [Fact]
    public void A_Reduction_Row_Leaving_A_Band_Not_Given_Is_Refused_As_Values()
    {
        Assert.Null(PublishedReduction.Find("glass"));
        foreach (var row in PublishedReduction.Rows)
            Assert.Throws<InvalidOperationException>(() => row.ToBandValues());
        var complete = new ReductionRow("x", "y", 0.1f, [1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f]);
        Assert.Equal(new BandValues([1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f]), complete.ToBandValues());
    }
}
