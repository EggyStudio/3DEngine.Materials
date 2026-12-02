using Xunit;

namespace Materials.Tests;

public class PictureQualityTests
{
    private static byte[] Modes() => File.ReadAllBytes(Path.Combine(Repository.References, "encoder", "source", "modes.rgba"));

    [Fact]
    public void An_Error_Of_One_In_Every_Channel_Is_48_Decibels_And_No_Error_Is_Infinite()
    {
        // 10 log10(255 squared), the figure of a mean squared error of one.
        byte[] source = [10, 20, 30, 255, 40, 50, 60, 255];
        byte[] off = [11, 19, 31, 254, 41, 49, 61, 254];
        Assert.Equal(10 * Math.Log10(255.0 * 255.0), PictureQuality.Psnr(source, off), 1e-9);
        Assert.Equal(double.PositiveInfinity, PictureQuality.Psnr(source, source));
    }

    [Fact]
    public void Only_The_Channels_Asked_For_Are_Compared()
    {
        byte[] source = [10, 20, 30, 255];
        byte[] off = [10, 20, 99, 0];
        Assert.Equal(double.PositiveInfinity, PictureQuality.Psnr(source, off, 2));
        Assert.True(double.IsFinite(PictureQuality.Psnr(source, off, 3)));
    }

    [Fact]
    public void A_Mean_Squared_Error_Of_Four_Is_The_42_Decibels_Where_The_Writer_Tries_Another_Mode()
    {
        // The script's MODE1_ABOVE and MODE7_ABOVE are a mean squared error of 4 a channel, and an
        // error of 2 in every channel of every texel is one.
        byte[] source = [100, 100, 100, 255];
        byte[] off = [102, 98, 102, 253];
        Assert.Equal(10 * Math.Log10(255.0 * 255.0 / 4.0), PictureQuality.Psnr(source, off), 1e-9);
        Assert.InRange(PictureQuality.Psnr(source, off), 42.0, 42.2);
    }

    [Fact]
    public void An_Error_In_The_Dark_Weighs_More_Than_The_Same_Step_In_The_Light_In_The_Hdr_Figure()
    {
        // 0.01 to 0.02 moves x over one plus x by about 0.0098, and 100 to 100.01 by a hundred
        // thousandth of that.
        Half[] source = [(Half)0.01f, (Half)0.01f, (Half)0.01f, Half.One];
        Half[] dark = [(Half)0.02f, (Half)0.02f, (Half)0.02f, Half.One];
        Half[] light = [(Half)100f, (Half)100f, (Half)100f, Half.One];
        Half[] lighter = [(Half)101f, (Half)101f, (Half)101f, Half.One];
        Assert.True(PictureQuality.PsnrHdr(source, dark) < PictureQuality.PsnrHdr(light, lighter));
        Assert.Equal(-20.0 * Math.Log10(0.02 / 1.02 - 0.01 / 1.01), PictureQuality.PsnrHdr(source, dark), 0.01);
    }

    [Fact]
    public void The_Hdr_Figure_Leaves_Out_The_Alpha_And_Reads_A_Value_Bc6h_Cannot_Hold_As_The_Nearest_It_Can()
    {
        Half[] source = [Half.PositiveInfinity, (Half)(-1f), Half.NaN, Half.One];
        Half[] held = [Half.MaxValue, Half.Zero, Half.Zero, Half.Zero];
        Assert.Equal(double.PositiveInfinity, PictureQuality.PsnrHdr(source, held));
    }

    [Fact]
    public void A_Bc6h_Picture_The_Writer_Wrote_Reads_Above_Its_Figure()
    {
        // The reference picture of a sun over a dark ground, read at the figure the writer reaches
        // today, a half decibel under it so a change that costs more than that shows.
        var bytes = File.ReadAllBytes(Path.Combine(Repository.References, "encoder", "source", "hdr.rgbah"));
        var source = Enumerable.Range(0, bytes.Length / 2).Select(at => BitConverter.ToHalf(bytes, at * 2)).ToArray();
        var decoded = Ktx2.Read(Ktx2Writer.EncodeHdr(source, 22, 18)).DecodeHdr();
        Assert.InRange(PictureQuality.PsnrHdr(source, decoded), 26.7, double.PositiveInfinity);
    }

    [Fact]
    public void Mismatched_Pictures_Are_Refused()
    {
        Assert.Throws<ArgumentException>(() => PictureQuality.Psnr(new byte[8], new byte[4]));
        Assert.Throws<ArgumentException>(() => PictureQuality.Psnr(new byte[6], new byte[6]));
        Assert.Throws<ArgumentException>(() => PictureQuality.Psnr(new byte[4], new byte[4], 0));
        Assert.Throws<ArgumentException>(() => PictureQuality.Psnr(new byte[4], new byte[4], 5));
        Assert.Throws<ArgumentException>(() => PictureQuality.Bc7ByMode(new byte[4], new byte[16], 4, 4));
        Assert.Throws<ArgumentException>(() => PictureQuality.PsnrHdr(new Half[8], new Half[4]));
        Assert.Throws<ArgumentException>(() => PictureQuality.PsnrHdr(new Half[6], new Half[6]));
    }

    [Fact]
    public void Each_BC7_Mode_The_Writer_Uses_Holds_Its_Blocks_Above_Its_Figure()
    {
        // The reference picture's sixteen blocks, four of three opaque colors in mode 1, eight of
        // gradients in mode 6 and four of a cut edge with alpha in mode 7, read at the figures the
        // writer reaches today, the floors a half decibel under them so a change that costs more
        // than that shows.
        var rgba = Modes();
        var by = PictureQuality.Bc7ByMode(rgba, Ktx2.Read(Ktx2Writer.Encode(rgba, 16, 16, ColorSpace.Srgb)).Levels[0], 16, 16);
        Assert.Equal([0, 4, 0, 0, 0, 0, 8, 4], by.Select(mode => mode.Blocks));
        Assert.InRange(by[1].Psnr, 53.6, double.PositiveInfinity);
        Assert.InRange(by[6].Psnr, 54.9, double.PositiveInfinity);
        Assert.InRange(by[7].Psnr, 41.1, double.PositiveInfinity);
        Assert.Equal(double.PositiveInfinity, by[0].Psnr);
    }

    [Fact]
    public void The_Whole_Picture_Written_In_BC7_Is_Held_Above_Its_Figure()
    {
        var rgba = Modes();
        var read = Ktx2.Read(Ktx2Writer.Encode(rgba, 16, 16, ColorSpace.Srgb));
        Assert.InRange(PictureQuality.Psnr(rgba, read.Decode(0)), 46.5, double.PositiveInfinity);
    }

    [Theory]
    [InlineData(PictureFormat.Bc5, 2, 44.1)]
    [InlineData(PictureFormat.Bc4, 1, 41.6)]
    public void A_Normal_And_A_Depth_Are_Held_Above_Their_Figures_In_The_Channels_They_Keep(PictureFormat format, int channels, double floor)
    {
        var rgba = Modes();
        var read = Ktx2.Read(Ktx2Writer.Encode(rgba, 16, 16, format, ColorSpace.Linear));
        Assert.InRange(PictureQuality.Psnr(rgba, read.Decode(0), channels), floor, double.PositiveInfinity);
    }

    [Fact]
    public void A_Picture_Not_A_Multiple_Of_Four_Is_Measured_Over_Its_Own_Texels()
    {
        // The texels of a block past the picture's edge are read by no one, and must not count.
        var rgba = Modes();
        var crop = new byte[5 * 5 * 4];
        for (int y = 0; y < 5; y++) Array.Copy(rgba, y * 16 * 4, crop, y * 5 * 4, 5 * 4);
        var blocks = Ktx2.Read(Ktx2Writer.Encode(crop, 5, 5, ColorSpace.Linear)).Levels[0];
        var by = PictureQuality.Bc7ByMode(crop, blocks, 5, 5);
        Assert.Equal(4, by.Sum(mode => mode.Blocks));
    }
}
