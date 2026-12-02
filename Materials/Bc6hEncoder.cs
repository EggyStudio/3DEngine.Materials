using System.Buffers.Binary;

namespace Materials;

// The BC6H encoder Ktx2Writer.EncodeHdr uses, the script's in scripts/textures.py step for step,
// so the two write the same bytes. Each block is in the mode of one subset with two endpoints of
// ten bits and four bit indices. Every sum a block takes is an integer, and the levels' sums are
// doubles added in the order the script adds them, with no fused multiply.
internal static class Bc6hEncoder
{
    private static readonly int[] Weights = [0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64];

    // A picture and each level under it down to a texel, each a width, a height and the red, green
    // and blue of its texels as doubles held to BC6H's range. A level is the box mean of the one
    // above, in linear light.
    internal static List<(int Width, int Height, double[] Values)> Levels(ReadOnlySpan<Half> rgba, int width, int height)
    {
        var top = new double[3 * width * height];
        for (int i = 0; i < width * height; i++)
            for (int c = 0; c < 3; c++) top[3 * i + c] = Clamp((double)rgba[4 * i + c]);
        var levels = new List<(int Width, int Height, double[] Values)> { (width, height, top) };
        while (width > 1 || height > 1)
        {
            top = Halved(top, width, height);
            (width, height) = (Math.Max(width / 2, 1), Math.Max(height / 2, 1));
            levels.Add((width, height, top));
        }

        return levels;
    }

    // A number held to BC6H's range, a negative or not-a-number one zero.
    internal static double Clamp(double value) => !(value > 0) ? 0.0 : value > 65504.0 ? 65504.0 : value;

    // For each of the output texels a side of size texels halves to, the source texels it covers
    // and the integer share of each. Both are laid on a line of size times output, the source
    // texels each output long and the new ones each size long.
    private static List<(int Source, int Share)>[] Overlaps(int size, int output)
    {
        var rows = new List<(int Source, int Share)>[output];
        for (int i = 0; i < output; i++)
        {
            rows[i] = [];
            int low = i * size, high = (i + 1) * size;
            for (int j = 0; j < size; j++)
            {
                int share = Math.Min((j + 1) * output, high) - Math.Max(j * output, low);
                if (share > 0) rows[i].Add((j, share));
            }
        }

        return rows;
    }

    // The texels halved across and then down, each new one the mean of the ones it covers, the sum
    // taken in order from the first with no compensation.
    private static double[] Halved(double[] values, int width, int height)
    {
        int across = Math.Max(width / 2, 1), down = Math.Max(height / 2, 1);
        var columns = Overlaps(width, across);
        var rows = Overlaps(height, down);
        var wide = new double[3 * across * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < across; x++)
        for (int c = 0; c < 3; c++)
        {
            double total = 0.0;
            foreach (var (j, share) in columns[x]) total += share * values[(y * width + j) * 3 + c];
            wide[(y * across + x) * 3 + c] = total / width;
        }

        var output = new double[3 * across * down];
        for (int y = 0; y < down; y++)
        for (int x = 0; x < across; x++)
        for (int c = 0; c < 3; c++)
        {
            double total = 0.0;
            foreach (var (j, share) in rows[y]) total += share * wide[(j * across + x) * 3 + c];
            output[(y * across + x) * 3 + c] = total / height;
        }

        return output;
    }

    // The 15 bits of the half-precision float nearest a number from zero to 65504, ties to the
    // even, which is the largest code, 0x7BFF, for a number past it. A number below the smallest
    // normal one is rounded on its multiple of 2^-24, and one that rounds up to the next power of
    // two carries into the exponent.
    internal static int Code(double value)
    {
        if (!(value > 0)) return 0;
        if (value >= 65504.0) return 0x7BFF;
        if (value < 6.103515625e-05) return (int)Math.Round(value * 16777216.0, MidpointRounding.ToEven);
        int exponent = Math.ILogB(value);
        return Math.Min(0x7BFF, ((exponent + 15) << 10) + (int)Math.Round(Math.ScaleB(value, 10 - exponent), MidpointRounding.ToEven) - 1024);
    }

    // A level's blocks, 16 bytes each, a level smaller than a block repeating its edge.
    internal static byte[] Blocks(double[] values, int width, int height)
    {
        var output = new List<byte>();
        var texels = new int[16][];
        for (int by = 0; by < Math.Max(height, 4); by += 4)
        for (int bx = 0; bx < Math.Max(width, 4); bx += 4)
        {
            for (int i = 0; i < 16; i++)
            {
                int x = Math.Min(bx + i % 4, width - 1), y = Math.Min(by + i / 4, height - 1), at = (y * width + x) * 3;
                texels[i] = [Code(values[at]), Code(values[at + 1]), Code(values[at + 2])];
            }

            output.AddRange(Block(texels));
        }

        return [.. output];
    }

    // One block as the script's bc6h_block writes it. The endpoints start at the texels farthest
    // along the principal axis of the codes, found by four rounds of power iteration in integers,
    // and are fitted again by least squares from the indices they give, the least error of the
    // start and two fits kept. The error is taken on the codes a reader decodes to, the half-float
    // bits, which are near a logarithm of the light, so a dark texel's error counts as a bright
    // one's of the same ratio.
    private static byte[] Block(int[][] texels)
    {
        var sums = new long[3];
        foreach (var texel in texels)
            for (int c = 0; c < 3; c++) sums[c] += texel[c];
        var cover = new long[3, 3];
        for (int c = 0; c < 3; c++)
        for (int d = 0; d < 3; d++)
        {
            long product = 0;
            foreach (var texel in texels) product += (long)texel[c] * texel[d];
            cover[c, d] = 16 * product - sums[c] * sums[d];
        }

        var axis = new long[3];
        for (int c = 0; c < 3; c++) axis[c] = texels.Max(texel => texel[c]) - texels.Min(texel => texel[c]);
        for (int round = 0; round < 4; round++)
        {
            var step = new long[3];
            for (int c = 0; c < 3; c++)
                for (int d = 0; d < 3; d++) step[c] += cover[c, d] * axis[d];
            long top = step.Max(Math.Abs);
            if (top == 0) break;
            int shift = Math.Max(0, 64 - System.Numerics.BitOperations.LeadingZeroCount((ulong)top) - 20);
            for (int c = 0; c < 3; c++) axis[c] = step[c] >> shift;
        }

        var along = new long[16];
        for (int i = 0; i < 16; i++)
            for (int c = 0; c < 3; c++) along[i] += texels[i][c] * axis[c];
        int first = 0, last = 0;
        for (int i = 1; i < 16; i++)
        {
            if (along[i] < along[first]) first = i;
            if (along[i] > along[last]) last = i;
        }

        // The interpolation's number a code stands for, the nearest of the 16 bits a reader reduces
        // to that code.
        var wide = new int[16][];
        for (int i = 0; i < 16; i++)
            wide[i] = [.. texels[i].Select(code => Math.Min(65535, (code * 64 + 15) / 31))];
        int[] end0 = [.. wide[first].Select(value => Math.Min(1023, value / 64))];
        int[] end1 = [.. wide[last].Select(value => Math.Min(1023, value / 64))];

        (long Error, int[] First, int[] Second, int[] Indices)? best = null;
        for (int round = 0; round < 3; round++)
        {
            var fit = Fit(texels, end0, end1);
            if (best is null || fit.Error < best.Value.Error) best = fit;
            var refined = Refit(wide, fit.Indices);
            if (refined is null) break;
            (end0, end1) = refined.Value;
        }

        var (_, one, two, indices) = best!.Value;

        // The first texel's index keeps its top bit zero, as the format stores three bits of it,
        // and the weights are mirrored about the middle, so the ends swap and every index turns
        // about.
        if (indices[0] >= 8)
        {
            (one, two) = (two, one);
            for (int i = 0; i < 16; i++) indices[i] = 15 - indices[i];
        }

        UInt128 bits = 3;
        int at = 5;
        foreach (var end in new[] { one, two })
            foreach (int value in end)
            {
                bits |= (UInt128)value << at;
                at += 10;
            }

        for (int i = 0; i < 16; i++)
        {
            bits |= (UInt128)indices[i] << at;
            at += i == 0 ? 3 : 4;
        }

        var block = new byte[16];
        BinaryPrimitives.WriteUInt128LittleEndian(block, bits);
        return block;
    }

    // The 16-bit number a ten-bit endpoint stands for.
    private static int Unquantized(int value) => value == 0 ? 0 : value == 1023 ? 0xFFFF : value * 64 + 32;

    // The sixteen colors, three codes each, a block's two endpoints give, as a reader interpolates
    // in 16 bits and then reduces to half-float bits.
    private static int[] Palette(int[] first, int[] second)
    {
        var palette = new int[48];
        for (int i = 0; i < 16; i++)
            for (int c = 0; c < 3; c++)
                palette[3 * i + c] = ((Unquantized(first[c]) * (64 - Weights[i]) + Unquantized(second[c]) * Weights[i] + 32) >> 6) * 31 >> 6;
        return palette;
    }

    // The error, the endpoints and the indices of the palette's colors nearest the texels in the
    // squared difference of the codes, a lower index the nearer where two are equally near.
    private static (long Error, int[] First, int[] Second, int[] Indices) Fit(int[][] texels, int[] first, int[] second)
    {
        var palette = Palette(first, second);
        long error = 0;
        var indices = new int[16];
        for (int i = 0; i < 16; i++)
        {
            long nearest = long.MaxValue;
            for (int j = 0; j < 16; j++)
            {
                long distance = 0;
                for (int c = 0; c < 3; c++) distance += (long)(texels[i][c] - palette[j * 3 + c]) * (texels[i][c] - palette[j * 3 + c]);
                if (distance < nearest) (nearest, indices[i]) = (distance, j);
            }

            error += nearest;
        }

        return (error, first, second, indices);
    }

    // The endpoints by which the indices' weights, a 64th each, come nearest the texels in the
    // least squares, as ten-bit numbers, or null where every texel has the same weight.
    private static (int[], int[])? Refit(int[][] wide, int[] indices)
    {
        long a = 0, b = 0, c = 0;
        var x = new long[3];
        var y = new long[3];
        for (int i = 0; i < 16; i++)
        {
            long w = Weights[indices[i]];
            a += (64 - w) * (64 - w);
            b += (64 - w) * w;
            c += w * w;
            for (int k = 0; k < 3; k++)
            {
                x[k] += (64 - w) * 64 * wide[i][k];
                y[k] += w * 64 * wide[i][k];
            }
        }

        long determinant = a * c - b * b;
        if (determinant == 0) return null;
        var ends = new int[2][];
        for (int e = 0; e < 2; e++)
        {
            ends[e] = new int[3];
            for (int k = 0; k < 3; k++)
            {
                long numerator = e == 0 ? x[k] * c - y[k] * b : a * y[k] - b * x[k];
                ends[e][k] = (int)Math.Min(1023, Math.Max(0, FloorDivide(numerator, 64 * determinant)));
            }
        }

        return (ends[0], ends[1]);
    }

    // The quotient rounded down, as Python's // gives it, for a positive divisor.
    private static long FloorDivide(long dividend, long divisor) =>
        dividend >= 0 ? dividend / divisor : -((-dividend + divisor - 1) / divisor);
}
