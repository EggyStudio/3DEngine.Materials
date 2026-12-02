using Xunit;

namespace Materials.Tests;

public class Ktx2WriterTests
{
    private static readonly string Reference = Path.Combine(Repository.References, "encoder");

    // The drawn tile, 16 by 16 texels whose color runs along x alone, as RGBA with an opaque alpha.
    private static byte[] Tile()
    {
        var ppm = File.ReadAllBytes(Path.Combine(Reference, "source", "gradient.ppm"));
        var header = "P6\n16 16\n255\n".Length;
        var rgba = new byte[16 * 16 * 4];
        for (int at = 0; at < 16 * 16; at++)
        {
            ppm.AsSpan(header + at * 3, 3).CopyTo(rgba.AsSpan(at * 4));
            rgba[at * 4 + 3] = 255;
        }

        return rgba;
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_For_A_Tile_Mode_6_Holds()
    {
        var written = Ktx2Writer.Encode(Tile(), 16, 16, ColorSpace.Srgb);
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "gradient-albedo.ktx2")), written);
        var read = Ktx2.Read(written);
        Assert.Equal((PictureFormat.Bc7, ColorSpace.Srgb, 5), (read.Format, read.ColorSpace, read.Levels.Count));
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_For_Blocks_Of_Modes_1_And_7()
    {
        // Three opaque colors a block, an opaque gradient and a leaf's cut edge with its vein,
        // which the script writes in modes 1, 6 and 7.
        var rgba = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-albedo.ktx2")), Ktx2Writer.Encode(rgba, 16, 16, ColorSpace.Srgb));
    }

    [NeedsPillowFact]
    public void The_Scripts_Encoding_Of_A_Raw_Picture_Writes_The_Reference()
    {
        var folder = Directory.CreateTempSubdirectory("materials-encode-");
        try
        {
            var written = Path.Combine(folder.FullName, "modes.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "modes.rgba"), "16", "16", written);
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-albedo.ktx2")), File.ReadAllBytes(written));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData(PictureFormat.Bc5, "modes-bc5.ktx2")]
    [InlineData(PictureFormat.Bc4, "modes-bc4.ktx2")]
    public void The_Writer_Writes_The_Scripts_Bytes_In_Bc5_And_Bc4(PictureFormat format, string reference)
    {
        // BC5 of the picture's red and green and BC4 of its red, as a normal and a depth hold them.
        var rgba = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, reference)), Ktx2Writer.Encode(rgba, 16, 16, format, ColorSpace.Linear));
    }

    [NeedsPillowFact]
    public void The_Scripts_Bc5_And_Bc4_Write_Their_References()
    {
        var folder = Directory.CreateTempSubdirectory("materials-bc45-");
        try
        {
            foreach (var format in new[] { "bc5", "bc4" })
            {
                var written = Path.Combine(folder.FullName, format + ".ktx2");
                Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "modes.rgba"), "16", "16", written, "--format", format);
                Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, $"modes-{format}.ktx2")), File.ReadAllBytes(written));
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_In_Bc1_In_Both_Color_Spaces()
    {
        // BC1 of the picture's color, sRGB with levels that are halves of light, and linear on
        // sides that halve unevenly.
        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var written = Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc1Rgb, ColorSpace.Srgb);
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-bc1.ktx2")), written);
        var read = Ktx2.Read(written);
        Assert.Equal((PictureFormat.Bc1Rgb, ColorSpace.Srgb, 5), (read.Format, read.ColorSpace, read.Levels.Count));

        var odd = File.ReadAllBytes(Path.Combine(Reference, "source", "odd.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "odd-bc1.ktx2")), Ktx2Writer.Encode(odd, 12, 10, PictureFormat.Bc1Rgb, ColorSpace.Linear));
    }

    [NeedsPillowFact]
    public void The_Scripts_Bc1_Writes_Its_References()
    {
        var folder = Directory.CreateTempSubdirectory("materials-bc1-");
        try
        {
            var modes = Path.Combine(folder.FullName, "modes.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "modes.rgba"), "16", "16", modes, "--format", "bc1");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-bc1.ktx2")), File.ReadAllBytes(modes));
            var odd = Path.Combine(folder.FullName, "odd.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "odd.rgba"), "12", "10", odd, "--format", "bc1", "--linear");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "odd-bc1.ktx2")), File.ReadAllBytes(odd));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void A_Bc1_File_Is_Half_The_Size_Of_A_Bc7_Files_Blocks()
    {
        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var bc7 = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, ColorSpace.Srgb));
        var bc1 = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc1Rgb, ColorSpace.Srgb));
        for (int level = 0; level < bc7.Levels.Count; level++)
            Assert.Equal(bc7.Levels[level].Length, 2 * bc1.Levels[level].Length);
    }

    [Fact]
    public void A_Block_Of_One_Color_Is_Written_With_Index_Zero_And_Never_The_Transparent_Black()
    {
        // The fourth color of a block whose endpoints are one is transparent black in BC1 with
        // alpha, so every index is zero and the block decodes to the endpoint.
        byte[] picture = [.. Enumerable.Repeat<byte>(0, 16).SelectMany(_ => new byte[] { 0, 0, 0, 255 })];
        var read = Ktx2.Read(Ktx2Writer.Encode(picture, 4, 4, PictureFormat.Bc1Rgb, ColorSpace.Linear));
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 }, read.Levels[0]);
    }

    [Fact]
    public void Bc1_Holds_A_Smooth_Tile_Near_44_Decibels_And_A_Block_Of_Three_Colors_Off_A_Line_Is_Its_Limit()
    {
        // The tile whose color runs along x alone lies near one line a block, which two endpoints
        // hold. Three colors a block that are not on a line, the first four blocks of the modes
        // picture, cannot be held by four colors on one.
        var tile = Tile();
        var smooth = Ktx2.Read(Ktx2Writer.Encode(tile, 16, 16, PictureFormat.Bc1Rgb, ColorSpace.Linear)).Decode(0);
        Assert.InRange(PictureQuality.Psnr(tile, smooth, 3), 43.0, 45.0);

        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var read = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc1Rgb, ColorSpace.Srgb)).Decode(0);
        Assert.InRange(PictureQuality.Psnr(modes, read, 3), 20.0, 21.0);
        var bc7 = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, ColorSpace.Srgb)).Decode(0);
        Assert.True(PictureQuality.Psnr(modes, bc7, 3) > 45.0);
    }

    // The modes picture's alpha is cut or whole, so a picture whose alpha runs through every level
    // holds what the alpha half of a BC3 block does with levels between its ends.
    private static byte[] Ramp()
    {
        var rgba = new byte[16 * 16 * 4];
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
        {
            int at = (y * 16 + x) * 4;
            rgba[at] = (byte)(x * 16 + y);
            rgba[at + 1] = (byte)(255 - x * 12);
            rgba[at + 2] = (byte)(y * 15);
            rgba[at + 3] = (byte)(x * 16 + y);
        }

        return rgba;
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_In_Bc3_In_Both_Color_Spaces()
    {
        // The alpha as a Bc4 block holds it and the color as a Bc1Rgb block does, sRGB with levels
        // that are halves of light and alpha, and linear on sides that halve unevenly.
        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var written = Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc3, ColorSpace.Srgb);
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-bc3.ktx2")), written);
        var read = Ktx2.Read(written);
        Assert.Equal((PictureFormat.Bc3, ColorSpace.Srgb, 5), (read.Format, read.ColorSpace, read.Levels.Count));

        var odd = File.ReadAllBytes(Path.Combine(Reference, "source", "odd.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "odd-bc3.ktx2")), Ktx2Writer.Encode(odd, 12, 10, PictureFormat.Bc3, ColorSpace.Linear));
    }

    [NeedsPillowFact]
    public void The_Scripts_Bc3_Writes_Its_References_And_A_Picture_Whose_Alpha_Runs_Through_Every_Level()
    {
        var folder = Directory.CreateTempSubdirectory("materials-bc3-");
        try
        {
            var modes = Path.Combine(folder.FullName, "modes.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "modes.rgba"), "16", "16", modes, "--format", "bc3");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "modes-bc3.ktx2")), File.ReadAllBytes(modes));
            var odd = Path.Combine(folder.FullName, "odd.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "odd.rgba"), "12", "10", odd, "--format", "bc3", "--linear");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "odd-bc3.ktx2")), File.ReadAllBytes(odd));

            var ramp = Path.Combine(folder.FullName, "ramp.rgba");
            File.WriteAllBytes(ramp, Ramp());
            var srgb = Path.Combine(folder.FullName, "srgb.ktx2");
            Programs.Script("textures.py", "--encode", ramp, "16", "16", srgb, "--format", "bc3");
            Assert.Equal(File.ReadAllBytes(srgb), Ktx2Writer.Encode(Ramp(), 16, 16, PictureFormat.Bc3, ColorSpace.Srgb));
            var linear = Path.Combine(folder.FullName, "linear.ktx2");
            Programs.Script("textures.py", "--encode", ramp, "16", "16", linear, "--format", "bc3", "--linear");
            Assert.Equal(File.ReadAllBytes(linear), Ktx2Writer.Encode(Ramp(), 16, 16, PictureFormat.Bc3, ColorSpace.Linear));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void A_Bc3_File_Is_The_Size_Of_A_Bc7_Files_Blocks()
    {
        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var bc7 = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, ColorSpace.Srgb));
        var bc3 = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc3, ColorSpace.Srgb));
        for (int level = 0; level < bc7.Levels.Count; level++)
            Assert.Equal(bc7.Levels[level].Length, bc3.Levels[level].Length);
    }

    [Fact]
    public void Bc3_Holds_An_Alpha_That_Runs_Through_Its_Levels_Within_Half_A_Step_And_The_Color_As_Bc1_Does()
    {
        // The alpha half has eight levels between its ends, so a block of four texels whose alpha
        // runs over 48 is held within 48 / 7 / 2, three and a half, and the color half is the
        // BC1 block's own.
        var ramp = Ramp();
        var read = Ktx2.Read(Ktx2Writer.Encode(ramp, 16, 16, PictureFormat.Bc3, ColorSpace.Linear)).Decode(0);
        for (int at = 3; at < ramp.Length; at += 4)
            Assert.InRange(Math.Abs(ramp[at] - read[at]), 0, 4);

        var bc1 = Ktx2.Read(Ktx2Writer.Encode(ramp, 16, 16, PictureFormat.Bc1Rgb, ColorSpace.Linear)).Decode(0);
        for (int at = 0; at < ramp.Length; at += 4)
            Assert.Equal(bc1.AsSpan(at, 3).ToArray(), read.AsSpan(at, 3).ToArray());
    }

    [Fact]
    public void Bc3_Holds_The_Modes_Pictures_Alpha_Exactly_And_Its_Color_As_Bc1_Does()
    {
        // The picture's alpha is zero or 255, the two ends a block's alpha half holds, so the
        // alpha comes back exact where its color is no nearer than BC1's.
        var modes = File.ReadAllBytes(Path.Combine(Reference, "source", "modes.rgba"));
        var read = Ktx2.Read(Ktx2Writer.Encode(modes, 16, 16, PictureFormat.Bc3, ColorSpace.Srgb)).Decode(0);
        for (int at = 3; at < modes.Length; at += 4)
            Assert.Equal(modes[at], read[at]);
        Assert.InRange(PictureQuality.Psnr(modes, read, 3), 20.0, 21.0);
    }

    [NeedsPillowFact]
    public void The_Script_Writes_The_Reference_From_Its_Source()
    {
        var folder = Directory.CreateTempSubdirectory("materials-writer-");
        try
        {
            var manifest = Path.Combine(folder.FullName, "textures.json");
            File.WriteAllText(manifest, "{\"entries\": [{\"name\": \"gradient\", \"source\": \"source\", \"size\": [16, 16], \"albedo\": {\"file\": \"gradient.ppm\"}}]}");
            Programs.Script("textures.py", manifest, "--sources", Reference, "--out", folder.FullName);
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "gradient-albedo.ktx2")), File.ReadAllBytes(Path.Combine(folder.FullName, "gradient", "albedo.ktx2")));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_For_Sides_That_Halve_Unevenly()
    {
        // 12 by 10, its levels 6 by 5, 3 by 2 and 1 by 1, each halved by the box Pillow resamples
        // with, two texels to one, five to two and three to one.
        var rgba = File.ReadAllBytes(Path.Combine(Reference, "source", "odd.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "odd-albedo.ktx2")), Ktx2Writer.Encode(rgba, 12, 10, ColorSpace.Srgb));
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_For_Bumps_Of_Twelve_By_Ten()
    {
        // A normal map of sine bumps whose normals part under each level, and a surface whose
        // roughness is widened by what they part to, on sides that halve unevenly.
        var normal = File.ReadAllBytes(Path.Combine(Reference, "source", "bumps-normal.rgba"));
        var surface = File.ReadAllBytes(Path.Combine(Reference, "source", "bumps-surface.rgba"));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "bumps-bc5.ktx2")), Ktx2Writer.Encode(normal, 12, 10, PictureFormat.Bc5, ColorSpace.Linear));
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "bumps-surface.ktx2")), Ktx2Writer.EncodeSurface(surface, normal, 12, 10));
    }

    [NeedsPillowFact]
    public void The_Script_Writes_The_Bumps_Its_References_Hold()
    {
        var folder = Directory.CreateTempSubdirectory("materials-bumps-");
        try
        {
            var normal = Path.Combine(Reference, "source", "bumps-normal.rgba");
            var surface = Path.Combine(folder.FullName, "surface.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "bumps-surface.rgba"), "12", "10", surface, "--linear", "--normal", normal);
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "bumps-surface.ktx2")), File.ReadAllBytes(surface));
            var bc5 = Path.Combine(folder.FullName, "normal.ktx2");
            Programs.Script("textures.py", "--encode", normal, "12", "10", bc5, "--format", "bc5");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "bumps-bc5.ktx2")), File.ReadAllBytes(bc5));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void An_Srgb_Level_Is_The_Mean_Of_Its_Texels_In_Linear_Light()
    {
        // Black beside white is half the light, 188 in sRGB's bytes, where a mean of the bytes
        // would say 128 and the level would show darker than the two seen together.
        byte[] picture = [0, 0, 0, 255, 255, 255, 255, 255];
        var read = Ktx2.Read(Ktx2Writer.Encode(picture, 2, 1, ColorSpace.Srgb));
        var level = read.Decode(1);
        for (int c = 0; c < 3; c++) Assert.InRange(level[c], 186, 190);
    }

    [Fact]
    public void A_Linear_Level_Is_The_Mean_Of_Its_Bytes()
    {
        byte[] picture = [0, 0, 0, 255, 255, 255, 255, 255];
        var level = Ktx2.Read(Ktx2Writer.Encode(picture, 2, 1, ColorSpace.Linear)).Decode(1);
        for (int c = 0; c < 3; c++) Assert.InRange(level[c], 126, 130);
    }

    // A normal of a tilt in X as a map holds it, X and Y in red and green, the rest as it is.
    private static byte[] Tilted(params double[] tilts) =>
        [.. tilts.SelectMany(tilt => new byte[] { (byte)Math.Round((tilt + 1.0) * 127.5), 128, 255, 255 })];

    [Fact]
    public void A_Normal_Maps_Level_Is_The_Mean_Of_Its_Normals_Made_A_Unit_Again()
    {
        // 0.8 across and 0.6 up beside one straight up: their sum is 0.8 across and 1.6 up, a
        // length of 0.8944, so the level's normal leans 0.8944 across by 0.4472, where a mean of
        // the bytes would have it lean 0.4 and be short.
        var level = Ktx2.Read(Ktx2Writer.Encode(Tilted(0.8, 0.0), 2, 1, PictureFormat.Bc5, ColorSpace.Linear)).Decode(1);
        Assert.InRange(level[0], 183, 187);
    }

    [Fact]
    public void Roughness_Is_Widened_By_The_Slope_Variance_Under_A_Level_And_Is_Closer_To_The_Bumps_Seen_Together()
    {
        // Two normals tilted 0.3 either way, one roughness. Their level's normal points straight
        // out with a length of 0.954, which is a spread the level's one lobe has to hold.
        const double tilt = 0.3;
        var surface = new byte[] { 255, 128, 0, 255, 255, 128, 0, 255 };
        var read = Ktx2.Read(Ktx2Writer.EncodeSurface(surface, Tilted(tilt, -tilt), 2, 1));
        Assert.InRange(read.Decode(0)[1], 126, 130);
        var widened = read.Decode(1)[1];
        Assert.InRange(widened, 157, 163);

        // Seen at the level against the two texels' mean lobe, in the half way's angle to the
        // level's normal, the widened lobe misses it by less, in the log of its height, than the
        // lobe of the roughness the box leaves.
        double Alpha(int rough) => SurfaceResponse.Alpha(rough / 255f);
        double Lobe(double degrees, double alpha) => SurfaceResponse.Distribution((float)Math.Cos(degrees * Math.PI / 180.0), (float)alpha);
        double tilted = Math.Asin(tilt) * 180.0 / Math.PI;
        double Miss(double alpha)
        {
            double total = 0.0;
            int count = 0;
            for (int degrees = -60; degrees <= 60; degrees += 2, count++)
            {
                double truth = (Lobe(degrees - tilted, Alpha(128)) + Lobe(degrees + tilted, Alpha(128))) / 2.0;
                total += Math.Abs(Math.Log(Lobe(degrees, alpha)) - Math.Log(truth));
            }

            return total / count;
        }

        Assert.True(Miss(Alpha(widened)) < Miss(Alpha(128)) * 0.8);
    }

    // The reference pictures' texels, four little-endian halves each.
    private static Half[] Halves(string name)
    {
        var bytes = File.ReadAllBytes(Path.Combine(Reference, "source", name));
        return [.. Enumerable.Range(0, bytes.Length / 2).Select(at => BitConverter.ToHalf(bytes, at * 2))];
    }

    [Fact]
    public void The_Writer_Writes_The_Scripts_Bytes_In_Bc6h_On_Sides_That_Halve_Evenly_And_Not()
    {
        var picture = Halves("hdr.rgbah");
        var written = Ktx2Writer.EncodeHdr(picture, 22, 18);
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "hdr-bc6h.ktx2")), written);
        var read = Ktx2.Read(written);
        Assert.Equal((PictureFormat.Bc6h, ColorSpace.Linear, 5), (read.Format, read.ColorSpace, read.Levels.Count));

        var odd = Halves("hdr-odd.rgbah");
        Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "hdr-odd-bc6h.ktx2")), Ktx2Writer.EncodeHdr(odd, 7, 5));
    }

    [NeedsPillowFact]
    public void The_Scripts_Bc6h_Writes_Its_References()
    {
        var folder = Directory.CreateTempSubdirectory("materials-bc6h-");
        try
        {
            var picture = Path.Combine(folder.FullName, "hdr.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "hdr.rgbah"), "22", "18", picture, "--format", "bc6h", "--linear");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "hdr-bc6h.ktx2")), File.ReadAllBytes(picture));
            var odd = Path.Combine(folder.FullName, "odd.ktx2");
            Programs.Script("textures.py", "--encode", Path.Combine(Reference, "source", "hdr-odd.rgbah"), "7", "5", odd, "--format", "bc6h", "--linear");
            Assert.Equal(File.ReadAllBytes(Path.Combine(Reference, "hdr-odd-bc6h.ktx2")), File.ReadAllBytes(odd));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void A_Bc6h_File_Carries_Its_Format_Descriptor_For_Unsigned_Floats()
    {
        var file = Ktx2Writer.EncodeHdr(Halves("hdr-odd.rgbah"), 7, 5);
        Assert.Equal(143u, BitConverter.ToUInt32(file, 12));
        // The descriptor's color model is 133, BC6H, its one sample 128 bits wide, stored as 127
        // and flagged as a float, with the limits of an unsigned float's range.
        var dfd = (int)BitConverter.ToUInt32(file, 48);
        Assert.Equal(133, file[dfd + 12]);
        Assert.Equal(127, file[dfd + 28 + 2]);
        Assert.Equal(0x80, file[dfd + 28 + 3]);
        Assert.Equal(0xBF800000u, BitConverter.ToUInt32(file, dfd + 28 + 8));
        Assert.Equal(0x7F800000u, BitConverter.ToUInt32(file, dfd + 28 + 12));
    }

    [Fact]
    public void A_Picture_Of_One_Light_Round_Trips_To_The_Light_Within_The_Formats_Step()
    {
        // A flat picture of 0.5, 2 and 300 is one color every texel, which the endpoints reach to
        // within a ten bit step, a thousandth of the largest half of the 16 bit number they scale.
        var halves = new Half[8 * 8 * 4];
        for (int at = 0; at < 64; at++)
        {
            halves[at * 4] = (Half)0.5f;
            halves[at * 4 + 1] = (Half)2f;
            halves[at * 4 + 2] = (Half)300f;
            halves[at * 4 + 3] = Half.One;
        }

        var read = Ktx2.Read(Ktx2Writer.EncodeHdr(halves, 8, 8));
        Assert.Equal(4, read.Levels.Count);
        for (int level = 0; level < 4; level++)
        {
            var decoded = read.DecodeHdr(level);
            for (int at = 0; at < decoded.Length; at += 4)
            {
                Assert.InRange((double)decoded[at], 0.49, 0.51);
                Assert.InRange((double)decoded[at + 1], 1.95, 2.05);
                Assert.InRange((double)decoded[at + 2], 290.0, 310.0);
                Assert.Equal(Half.One, decoded[at + 3]);
            }
        }
    }

    [Fact]
    public void A_Value_Bc6h_Cannot_Hold_Is_Written_As_The_Nearest_One_It_Can()
    {
        // Negative and not-a-number values are zero and infinity and the largest half is 65504, so
        // the two flat pictures decode to the same floats the clamped values would.
        var low = new Half[4 * 4 * 4];
        var high = new Half[4 * 4 * 4];
        for (int at = 0; at < 16; at++)
        {
            low[at * 4] = (Half)(-3f);
            low[at * 4 + 1] = Half.NaN;
            low[at * 4 + 2] = Half.NegativeInfinity;
            high[at * 4] = Half.PositiveInfinity;
            high[at * 4 + 1] = (Half)65504f;
            high[at * 4 + 2] = Half.MaxValue;
        }

        foreach (var (picture, expected) in new[] { (low, 0.0), (high, 65504.0) })
        {
            var decoded = Ktx2.Read(Ktx2Writer.EncodeHdr(picture, 4, 4)).DecodeHdr();
            for (int at = 0; at < decoded.Length; at += 4)
                for (int c = 0; c < 3; c++) Assert.Equal(expected, (double)decoded[at + c], 1.0);
        }
    }

    [Fact]
    public void A_Bc6h_Picture_Of_The_Wrong_Size_Is_Refused()
    {
        Assert.Throws<ArgumentException>(() => Ktx2Writer.EncodeHdr(new Half[4 * 4 * 4 - 1], 4, 4));
        Assert.Throws<ArgumentException>(() => Ktx2Writer.EncodeHdr([], 0, 4));
        Assert.Throws<ArgumentException>(() => Ktx2Writer.EncodeHdr([], 4, -1));
        Assert.Throws<ArgumentNullException>(() => Ktx2Writer.EncodeHdr(null!, 4, 4));
    }

    [Theory]
    [InlineData(0, 16)]
    [InlineData(16, -4)]
    public void A_Side_Below_One_Is_Refused(int width, int height)
    {
        Assert.Throws<ArgumentException>(() => Ktx2Writer.Encode([], width, height, ColorSpace.Linear));
    }
}
