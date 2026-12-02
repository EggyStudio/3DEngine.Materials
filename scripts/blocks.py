#!/usr/bin/env python3
"""Writes the block decoders' reference, Materials.Tests/references/blocks.json, from Pillow's own
decoders, which are written apart from the module's, so the tests read the module's against them.

    scripts/blocks.py

Each block is drawn from a seeded generator and decoded by Pillow as a picture in a DDS file,
sixteen a case. A BC7 mode's fields after its own bits are counted through rather than drawn, one
block a partition in a mode of partitions, so every row of the partition tables and every anchor is
read, and mode 4's rotations with its index selection and mode 5's rotations each in turn. The cases
are BC1 with its first color the greater and with it not, BC3 with its alpha's first end the
greater and with it not, BC4 with its first end the greater and with it not, BC5, BC7 in each of its
eight modes, and a picture of BC1, of BC3, of BC5 and of BC7 whose sides are not multiples of four,
whose blocks are cut at the right and the bottom. BC3's color half is read in four colors whichever
endpoint is the greater, as the format has it. The reserved
block of no mode is left to the tests, since Pillow decodes it as opaque black where the format's
specification gives zero in every channel. A texel is written as a GPU samples the format, so BC4's
value is red alone and BC5's two are red and green, with green and blue zero where the format holds
nothing and alpha 255. The same Pillow gives the same file, and the file names the version it was
written with.

BC6H's cases come last and differ. Pillow gives eight bits a channel where the format holds
half-precision floats below zero and past one, and its read of the signed format is wrong for
negative values and for the smallest ones, so the reference holds the bits of the halves, decoded by
a port of bcdec's routine, the decoder Pillow takes, written out below with its tables read from
bcdec's source. The port is held to Pillow where Pillow can be read, the unsigned format between
zero and one within one level of eight bits, and the script stops where it is not. A case is a mode
with its header bits set and the rest drawn, each partition of a two-subset mode in turn, for both
formats, then the reserved headers and a picture whose sides are not multiples of four.

The BC6H decoder below is a port of bcdec (https://github.com/iOrange/bcdec), the routine for
BC6H, its mode table, partition table and anchors, and its unquantizing and half arithmetic.
bcdec is published under the MIT License and the Unlicense at the licensee's choice, and the MIT
License is taken here, with the notice it asks to be kept:

    Copyright (c) 2022 Sergii Kudlai

    Permission is hereby granted, free of charge, to any person obtaining a copy of
    this software and associated documentation files (the "Software"), to deal in
    the Software without restriction, including without limitation the rights to
    use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
    of the Software, and to permit persons to whom the Software is furnished to do
    so, subject to the following conditions:

    The above copyright notice and this permission notice shall be included in all
    copies or substantial portions of the Software.

    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    SOFTWARE.
"""

import io
import json
import math
import os
import random
import struct

import PIL
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Materials.Tests", "references", "blocks.json")

# DXGI's numbers for the formats, which a DDS file's DX10 header names them by.
DXGI = {"Bc1": 71, "Bc3": 77, "Bc4": 80, "Bc5": 83, "Bc7": 98}
DXGI_HDR = {"Bc6h": 95, "Bc6hSigned": 96}
COUNT = 16


def dds(dxgi, blocks, width, height):
    """A DDS file of a picture's blocks with its DX10 header."""
    header = bytearray(124)
    struct.pack_into("<7I", header, 0, 124, 0x1 | 0x2 | 0x4 | 0x1000 | 0x80000, height, width, len(blocks), 0, 1)
    struct.pack_into("<2I4s", header, 72, 32, 0x4, b"DX10")
    struct.pack_into("<I", header, 104, 0x1000)
    return b"DDS " + bytes(header) + struct.pack("<5I", dxgi, 3, 0, 1, 0) + blocks


def texels(format, blocks, width=4, height=4):
    """The picture's texels as RGBA bytes, rows from the top, as a GPU samples the format."""
    image = Image.open(io.BytesIO(dds(DXGI[format], blocks, width, height)))
    image.load()
    raw = image.tobytes()
    if format == "Bc4":
        return b"".join(bytes((value, 0, 0, 255)) for value in raw)
    if format == "Bc5":
        return b"".join(bytes((raw[i], raw[i + 1], 0, 255)) for i in range(0, len(raw), 3))
    return raw


# BC6H's fourteen modes, each with its header code and the fields its endpoints are read from, in
# order, as a channel, an endpoint, a width and a shift, a trailing mark for bits read reversed.
BC6H_CODES = (0, 1, 2, 6, 10, 14, 18, 22, 26, 30, 3, 7, 11, 15)

# The precision of the first endpoint and then of the deltas of red, green and blue.
BC6H_PRECISION = (
    (10, 5, 5, 5), (7, 6, 6, 6), (11, 5, 4, 4), (11, 4, 5, 4), (11, 4, 4, 5), (9, 5, 5, 5),
    (8, 6, 5, 5), (8, 5, 6, 5), (8, 5, 5, 6), (6, 6, 6, 6), (10, 10, 10, 10), (11, 9, 9, 9),
    (12, 8, 8, 8), (16, 4, 4, 4),
)

BC6H_LAYOUTS = (
    "g2:1@4 b2:1@4 b3:1@4 r0:10 g0:10 b0:10 r1:5 g3:1@4 g2:4 g1:5 b3:1 g3:4 b1:5 b3:1@1 b2:4 r2:5 b3:1@2 r3:5 b3:1@3",
    "g2:1@5 g3:1@4 g3:1@5 r0:7 b3:1 b3:1@1 b2:1@4 g0:7 b2:1@5 b3:1@2 g2:1@4 b0:7 b3:1@3 b3:1@5 b3:1@4 r1:6 g2:4 g1:6 g3:4 b1:6 b2:4 r2:6 r3:6",
    "r0:10 g0:10 b0:10 r1:5 r0:1@10 g2:4 g1:4 g0:1@10 b3:1 g3:4 b1:4 b0:1@10 b3:1@1 b2:4 r2:5 b3:1@2 r3:5 b3:1@3",
    "r0:10 g0:10 b0:10 r1:4 r0:1@10 g3:1@4 g2:4 g1:5 g0:1@10 g3:4 b1:4 b0:1@10 b3:1@1 b2:4 r2:4 b3:1 b3:1@2 r3:4 g2:1@4 b3:1@3",
    "r0:10 g0:10 b0:10 r1:4 r0:1@10 b2:1@4 g2:4 g1:4 g0:1@10 b3:1 g3:4 b1:5 b0:1@10 b2:4 r2:4 b3:1@1 b3:1@2 r3:4 b3:1@4 b3:1@3",
    "r0:9 b2:1@4 g0:9 g2:1@4 b0:9 b3:1@4 r1:5 g3:1@4 g2:4 g1:5 b3:1 g3:4 b1:5 b3:1@1 b2:4 r2:5 b3:1@2 r3:5 b3:1@3",
    "r0:8 g3:1@4 b2:1@4 g0:8 b3:1@2 g2:1@4 b0:8 b3:1@3 b3:1@4 r1:6 g2:4 g1:5 b3:1 g3:4 b1:5 b3:1@1 b2:4 r2:6 r3:6",
    "r0:8 b3:1 b2:1@4 g0:8 g2:1@5 g2:1@4 b0:8 g3:1@5 b3:1@4 r1:5 g3:1@4 g2:4 g1:6 g3:4 b1:5 b3:1@1 b2:4 r2:5 b3:1@2 r3:5 b3:1@3",
    "r0:8 b3:1@1 b2:1@4 g0:8 b2:1@5 g2:1@4 b0:8 b3:1@5 b3:1@4 r1:5 g3:1@4 g2:4 g1:5 b3:1 g3:4 b1:6 b2:4 r2:5 b3:1@2 r3:5 b3:1@3",
    "r0:6 g3:1@4 b3:1 b3:1@1 b2:1@4 g0:6 g2:1@5 b2:1@5 b3:1@2 g2:1@4 b0:6 g3:1@5 b3:1@3 b3:1@5 b3:1@4 r1:6 g2:4 g1:6 g3:4 b1:6 b2:4 r2:6 r3:6",
    "r0:10 g0:10 b0:10 r1:10 g1:10 b1:10",
    "r0:10 g0:10 b0:10 r1:9 r0:1@10 g1:9 g0:1@10 b1:9 b0:1@10",
    "r0:10 g0:10 b0:10 r1:8 r0:2@10! g1:8 g0:2@10! b1:8 b0:2@10!",
    "r0:10 g0:10 b0:10 r1:4 r0:6@10! g1:4 g0:6@10! b1:4 b0:6@10!",
)

# The 32 partitions of two subsets, each texel's subset in reading order, and the texel whose index
# has its top bit left out besides the first.
BC6H_PARTITIONS = (
    "0011001100110011", "0001000100010001", "0111011101110111", "0001001100110111",
    "0000000100010011", "0011011101111111", "0001001101111111", "0000000100110111",
    "0000000000010011", "0011011111111111", "0000000101111111", "0000000000010111",
    "0001011111111111", "0000000011111111", "0000111111111111", "0000000000001111",
    "0000100011101111", "0111000100000000", "0000000010001110", "0111001100010000",
    "0011000100000000", "0000100011001110", "0000000010001100", "0111001100110001",
    "0011000100010000", "0000100010001100", "0110011001100110", "0011011001101100",
    "0001011111101000", "0000111111110000", "0111000110001110", "0011100110011100"
)
BC6H_ANCHORS = (15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 2, 8, 2, 2, 8, 8,
                15, 2, 8, 2, 2, 8, 8, 2, 2)
BC6H_WEIGHTS = {3: (0, 9, 18, 27, 37, 46, 55, 64),
                4: (0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64)}


def sign_extend(value, bits):
    return (value & ((1 << bits) - 1)) - ((value & (1 << (bits - 1))) << 1)


def unquantize(value, bits, signed):
    if not signed:
        if bits >= 15:
            return value
        if value == 0:
            return 0
        if value == (1 << bits) - 1:
            return 0xFFFF
        return ((value << 16) + 0x8000) >> bits
    if bits >= 16:
        return value
    magnitude = abs(value)
    if magnitude == 0:
        unquantized = 0
    elif magnitude >= (1 << (bits - 1)) - 1:
        unquantized = 0x7FFF
    else:
        unquantized = ((magnitude << 15) + 0x4000) >> (bits - 1)
    return -unquantized if value < 0 else unquantized


def finish(value, signed):
    if not signed:
        return (value * 31) >> 6
    magnitude = (abs(value) * 31) >> 5
    return 0x8000 | magnitude if value < 0 else magnitude


def bc6h(block, signed):
    """A BC6H block's sixteen texels as the bits of three halves each, in reading order."""
    bits = int.from_bytes(block, "little")

    def take(count):
        nonlocal bits
        value = bits & ((1 << count) - 1)
        bits >>= count
        return value

    mode = take(2)
    if mode > 1:
        code = mode | take(3) << 2
        if code not in BC6H_CODES:
            return [(0, 0, 0)] * 16
        mode = BC6H_CODES.index(code)
    # Four endpoints a channel, so the first is at four times the channel.
    ends = [0] * 12
    for field in BC6H_LAYOUTS[mode].split():
        reversed_bits = field.endswith("!")
        name, _, rest = field.rstrip("!").partition(":")
        width, _, shift = rest.partition("@")
        value = take(int(width))
        if reversed_bits:
            value = int(format(value, f"0{int(width)}b")[::-1], 2)
        ends["rgb".index(name[0]) * 4 + int(name[1])] |= value << int(shift or 0)
    subsets = 2 if mode < 10 else 1
    partition = take(5) if subsets == 2 else 0
    precision = BC6H_PRECISION[mode]
    for channel in range(3):
        base = channel * 4
        if signed:
            ends[base] = sign_extend(ends[base], precision[0])
        for end in range(1, subsets * 2):
            value = ends[base + end]
            if mode not in (9, 10) or signed:
                value = sign_extend(value, precision[1 + channel])
            if mode not in (9, 10):
                value = (value + ends[base]) & ((1 << precision[0]) - 1)
                if signed:
                    value = sign_extend(value, precision[0])
            ends[base + end] = value
        for end in range(subsets * 2):
            ends[base + end] = unquantize(ends[base + end], precision[0], signed)
    texels = []
    index_bits = 3 if subsets == 2 else 4
    for texel in range(16):
        subset = int(BC6H_PARTITIONS[partition][texel]) if subsets == 2 else 0
        anchor = texel == 0 or (subsets == 2 and texel == BC6H_ANCHORS[partition])
        weight = BC6H_WEIGHTS[index_bits][take(index_bits - anchor)]
        texels.append(tuple(
            finish((ends[channel * 4 + subset * 2] * (64 - weight)
                    + ends[channel * 4 + subset * 2 + 1] * weight + 32) >> 6, signed)
            for channel in range(3)))
    return texels


def hdr_texels(format, blocks, width=4, height=4):
    """
    The picture's texels as the bits of red, green and blue halves, four hexadecimal digits each,
    rows from the top, checked against Pillow's where Pillow can be read.
    """
    signed = format == "Bc6hSigned"
    across = (width + 3) // 4
    decoded = [bc6h(blocks[i:i + 16], signed) for i in range(0, len(blocks), 16)]
    out = []
    for y in range(height):
        for x in range(width):
            out.extend(decoded[y // 4 * across + x // 4][y % 4 * 4 + x % 4])
    if not signed:
        image = Image.open(io.BytesIO(dds(DXGI_HDR[format], blocks, width, height)))
        image.load()
        raw = image.tobytes()
        reserved = any(blocks[i] & 31 in (19, 23, 27, 31) for i in range(0, len(blocks), 16))
        for i, bits in enumerate(out):
            value = struct.unpack("<e", struct.pack("<H", bits))[0]
            want = math.floor(min(1.0, max(0.0, value)) * 255)
            if not reserved and abs(raw[i] - want) > 1:
                raise SystemExit(f"Pillow reads {raw[i]} where the port reads {value} ({want}).")
    return "".join(f"{bits:04x}" for bits in out)


def bc1(rng, greater):
    block = bytearray(rng.getrandbits(8) for _ in range(8))
    c0, c1 = struct.unpack_from("<2H", block)
    low, high = sorted((c0, c1))
    if low == high:
        high = min(high + 1, 0xFFFF)
        low = high - 1
    struct.pack_into("<2H", block, 0, *((high, low) if greater else (low, high)))
    return bytes(block)


def bc4(rng, greater):
    block = bytearray(rng.getrandbits(8) for _ in range(8))
    low, high = sorted(block[:2])
    block[0], block[1] = (high, low) if greater else (low, high)
    if greater and block[0] == block[1]:
        block[0] = min(255, block[0] + 1)
        block[1] = block[0] - 1
    return bytes(block)


# How many bits each BC7 mode gives its partition, after the mode's own bits.
PARTITION_BITS = (4, 6, 6, 6, 0, 0, 0, 6)


# How many bits each BC7 mode gives its rotation and its index selection after the partition's.
ROTATION_BITS = (0, 0, 0, 0, 2, 2, 0, 0)
SELECTION_BITS = (0, 0, 0, 0, 1, 0, 0, 0)


def bc7(rng, mode, case=0):
    """
    A block of random bits in a mode, the mode's bits a run of zeros then a one, and the fields
    after them set from the case, the partition where the mode has partitions and the rotation and
    the index selection where it has those, so a run of cases reads each value.
    """
    value = rng.getrandbits(128)
    value = (value >> (mode + 1) << (mode + 1)) | (1 << mode)
    bits = PARTITION_BITS[mode] + ROTATION_BITS[mode] + SELECTION_BITS[mode]
    if bits:
        value = (value & ~(((1 << bits) - 1) << (mode + 1))) | ((case % (1 << bits)) << (mode + 1))
    return value.to_bytes(16, "little")


def bc6h_block(rng, mode, case=0):
    """
    A block of random bits in a mode, the header bits set, and in a two-subset mode the partition
    set from the case, after the 77 bits before it, so a run of cases reads each partition.
    """
    code = BC6H_CODES[mode]
    length = 2 if mode < 2 else 5
    value = rng.getrandbits(128)
    value = (value >> length << length) | code
    if mode < 10:
        value = (value & ~(31 << 77)) | ((case % 32) << 77)
    return value.to_bytes(16, "little")


def main():
    rng = random.Random(20261118)
    cases = []

    def case(name, format, blocks, width=4, height=4):
        cases.append({"name": name, "format": format, "width": width, "height": height,
                      "blocks": [{"block": b.hex(), "texels": texels(format, b, width, height).hex()} for b in blocks]})

    case("BC1, the first color the greater", "Bc1", [bc1(rng, True) for _ in range(COUNT)])
    case("BC1, the first color not the greater", "Bc1", [bc1(rng, False) for _ in range(COUNT)])
    case("BC4, the first end the greater", "Bc4", [bc4(rng, True) for _ in range(COUNT)])
    case("BC4, the first end not the greater", "Bc4", [bc4(rng, False) for _ in range(COUNT)])
    case("BC5", "Bc5", [bc4(rng, rng.random() < 0.5) + bc4(rng, rng.random() < 0.5) for _ in range(COUNT)])
    for mode in range(8):
        count = max(COUNT, 1 << PARTITION_BITS[mode])
        case(f"BC7, mode {mode}", "Bc7", [bc7(rng, mode, i) for i in range(count)])

    # Pictures whose sides are not multiples of four, whole blocks cut at the right and the bottom.
    case("BC1, a 7 by 3 picture", "Bc1", [bc1(rng, i % 2 == 0) + bc1(rng, i % 2 == 1) for i in range(4)], 7, 3)
    case("BC5, a 5 by 6 picture", "Bc5", [b"".join(bc4(rng, True) + bc4(rng, False) for _ in range(4)) for _ in range(4)], 5, 6)
    case("BC7, a 6 by 5 picture", "Bc7", [b"".join(bc7(rng, rng.randrange(8), rng.getrandbits(8)) for _ in range(4)) for _ in range(4)], 6, 5)

    # BC3's cases come last, so the cases before them keep the blocks they were drawn with.
    case("BC3, the alpha's first end the greater", "Bc3", [bc4(rng, True) + bc1(rng, rng.random() < 0.5) for _ in range(COUNT)])
    case("BC3, the alpha's first end not the greater", "Bc3", [bc4(rng, False) + bc1(rng, rng.random() < 0.5) for _ in range(COUNT)])
    case("BC3, a 6 by 7 picture", "Bc3", [b"".join(bc4(rng, i % 2 == 0) + bc1(rng, True) for _ in range(4)) for i in range(4)], 6, 7)

    # BC6H's cases come last, after the rest, for the same reason.
    def hdr_case(name, format, blocks, width=4, height=4):
        cases.append({"name": name, "format": format, "width": width, "height": height, "hdr": True,
                      "blocks": [{"block": b.hex(), "texels": hdr_texels(format, b, width, height)}
                                 for b in blocks]})

    for format, label in (("Bc6h", "BC6H"), ("Bc6hSigned", "BC6H signed")):
        for mode in range(14):
            count = 32 if mode < 10 else COUNT
            hdr_case(f"{label}, mode {mode}", format, [bc6h_block(rng, mode, i) for i in range(count)])
        reserved = [(rng.getrandbits(128) >> 5 << 5 | code).to_bytes(16, "little") for code in (19, 23, 27, 31)]
        hdr_case(f"{label}, the reserved modes", format, reserved)
        hdr_case(f"{label}, a 6 by 5 picture", format,
                 [b"".join(bc6h_block(rng, rng.randrange(14), rng.getrandbits(5)) for _ in range(4)) for _ in range(4)], 6, 5)

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with open(OUT, "w", newline="\n") as file:
        json.dump({"pillow": PIL.__version__, "cases": cases}, file, indent=1)
        file.write("\n")
    print(f"{OUT}, {sum(len(c['blocks']) for c in cases)} blocks in {len(cases)} cases")


if __name__ == "__main__":
    main()
