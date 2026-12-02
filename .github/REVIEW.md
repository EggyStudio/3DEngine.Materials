# Review

Reviewed up to `7d0a427`, the repository's first commit, which holds the license alone. No run yet,
the workflow coming with item 2.

## Now

The module holds what a surface is for both engines, written once. Three things stand twice or apart
today and are its first content. The texture encoders stand in Modeling and in Vegetation. A level's
prototype pictures are found by Levels and painted by Modeling's colors. A lit surface's response
differs between the engines, GGX at an `f0` of 0.04 in 3DEngine against a split sum at `0.16 *
reflectance^2` in BevyCSharp, which RadianceCascades holds as a constant until one is chosen. The
order is the other modules', the documents, the skeleton, the code, then the engines and the modules
taking it.

1. **The documents, one commit.** AGENTS.md, README.md, `.github/STYLE.md`, `COMMITS.md` and
    `CODE_OF_CONDUCT.md`, `.gitignore` with `/.github/dump/` in it and `.gitattributes`, each as
    Landscape's and Sky's have them with the module's name in place, AGENTS.md's DEVLOG.md row
    linked once the file exists. Nothing is written that the module does not have yet. This commit
    is the first test of the commit form here (N 7.2 and N 7.6), and it carries NORM.md and this
    file.

2. **The skeleton, one commit after item 1.** `Materials.slnx`, `Materials/Materials.csproj` as a
    class library on net10.0, `Materials.Tests/` on xunit with a test that the library loads and the
    test of N 4.11 that reads the sources for a comment line past 100 columns, `build/version.txt`
    at `0.1` with `build/version.sh`, and `.github/workflows/build.yml` on a push with `test (os)`
    on ubuntu-24.04, windows-latest and macos-15, the strict build and the suite, as the other
    modules' workflow has it. Green on the three systems before item 3.

3. **The first Reply, written beside items 1 and 2.** What the module holds and what it leaves, read
    from the trees and not from memory. It reads Modeling's and Vegetation's texture encoders and
    says where they differ, Levels' `ILevelMaterials` and `LevelPictures` with Modeling's prototype
    colors, both engines' material types and what each draws a surface with, and the two surface
    responses RadianceCascades names in its Reply. It proposes the module's types as plain values
    and arrays (a material's description, its pictures' roles and color spaces, the surface response
    as functions in C# and in Slang if both are needed), the interface an engine binds through, and
    an order of parts, one commit each with its tests. The review answers, and that order stands.

4. **The modules and the engines take it.** A part another module holds today moves here by that
    module's session deleting its copy after this module's part is pushed, asked by message; each
    engine binds the module as a submodule under `modules/` in one commit of its own session. No
    package is published (Decision 2).

5. **The sound and body numbers, one commit.** Written on 2026-11-30 from the Acoustics module's
    design Reply, which reads them and names nothing else of Materials. `BandValues`, eight floats
    for the octave bands 63 to 8,000 Hz with an indexer, equality and a JSON form; `MaterialSound`
    with absorption by band as the share of energy a bounce takes, the sound reduction index in dB
    by band at a reference thickness in meters, and a scattering share from 0 to 1; `MaterialBody`
    with density in kg per cubic meter, friction as the engines mix it, bounce as the share of speed
    kept, and hardness as Young's modulus in pascals. Each material description gains the two as
    optional parts, read and written with the rest, and a table in the library gives published
    values for concrete, plasterboard, glass, hollow brick, solid timber, carpet, grass and water
    with each row's source named in its comment (N 3.6), the absorption rows from the published
    octave-band tables and the reduction rows from the walls' measured indices. Tests hold the JSON
    round trip, the indexer's bounds, the table's rows against their sources to the figure, and the
    refusals of a share outside 0 to 1. CHEATSHEET.md regenerated, the README's list of what a
    material holds extended by one sentence, no engine named. The module takes no dependency;
    Acoustics pins this commit as a submodule. Narrowed the same evening. The table holds only rows
    whose every figure is read from a checked source, a row naming which bands its source gives and
    the rest marked as not given rather than filled; no figure from memory. The commit goes with the
    types, the file part and the rows checked so far, and the walls Acoustics' tests name come as
    rows in a later commit here, their sources sent by Acoustics' session with the figures.

6. **The response keeps its energy.** Chosen on 2026-12-02 from the session's read of the tree
    against the README. Nothing tests the response's energy, and a rough metal loses some at
    roughness near one; a white furnace integral over the sphere per lobe reads the loss at each
    roughness, and where it passes a few percent a multiple-scattering compensation of the published
    kind is added and read against the same integral, the spheres capture retaken. One commit.

7. **The mip chains in linear light.** Chosen on 2026-12-02 from the session's read of the tree
    against the README. The chains are a box filter on stored values, so an sRGB picture is averaged
    encoded, a normal map's levels are not renormalized and no roughness carries the normal variance
    the levels lose; each is mended and read against a supersampled render of a normal-mapped
    textured sphere at distance, in the spheres' form. One commit.

8. **The other lobes.** Chosen on 2026-12-02 from the session's read of the tree against the README.
    The response stops at one specular lobe and a diffuse; clearcoat, sheen, anisotropy, specular
    and volume come one at a time as the glTF extensions define them, each read against the
    extension's formulas and a CPU integral of the lobe as the split sum is, the import reading each
    extension, the spheres capture gaining a row per lobe. One commit a lobe, clearcoat first.

9. **The encoder's quality and formats.** Chosen on 2026-12-02 from the session's read of the tree
    against the README. The writer is held to the script's bytes and not to a reference, and writes
    BC7, BC5 and BC4 alone; a quality figure per mode against a decode of its output, then BC1 and
    BC3 for opaque color at half the size and BC6H for HDR with a decoder added first, each read by
    its figure. One commit a format.

10. **Measured materials as fits.** Chosen on 2026-12-02 from the session's read of the tree against
    the README. No fitted rows exist, no measured metal set and no published roughness values, and
    the sound table holds six rows; each row taken from a published table named in its comment, read
    in a lit capture against the spheres, the sound rows as Acoustics finds them. One commit.

    Acoustics' item 11 needs a loss factor per material for a struck body's decay; the sound rows
    gain it from a published table, each row's source in its comment, and Acoustics carries a table
    of its own until this lands.

## Verdicts

One red run so far, settled at 10:25 on 2026-12-02 with `fe00254` green on the three systems.

1. **Run 46847596866 of `760aab6` was red on the three systems (2026-12-02).** The build with
    warnings as errors failed on every runner before any test ran, where the desktop's build was
    reported clean; the working copy held later edits to five of the files the commit touched, so
    the commit as it stands was not what was built. The mend is one commit on top of it that builds
    clean from a clean checkout of the commit itself, with the warning named in the reply, and the
    run is read again on it. A commit is built from the tree it commits, with the working copy's
    other edits stashed, before it is reported clean. The warning was an ambiguous cref to F0 in the
    class remark, which the specular commit's second overload made; `fe00254` names the three-
    parameter overload, pushed at 10:10, its run read next.

## Decisions

1. **The repository's birth.** The repository was made on 2026-11-18 as the eighth module, after the
    seven module sessions' first reports showed the texture encoders held twice, a level's prototype
    pictures reaching across two modules and the engines' two surface responses. It holds what a
    surface is as one library both engines use.

2. **A git submodule, not a package.** As in the other modules, the engines take the module as a git
    submodule under `modules/` and reference its project. No package id is published from here.

3. **The module knows no engine.** N 2.1. The module references no engine, package or bridge and no
    other module; what it needs of an engine is an interface the engine implements, and what it
    gives is plain values and arrays.

4. **The repository's terms are the owner's.** The license, the repository's settings and AGENTS.md
    beyond a row for a new path change by the owner's word alone (N 7.4).

5. **The module is worked by a session of its own.** From its first commit the module's session
    alone writes the module's source, tests and documents. Another session that needs something of
    the module asks its session in a message and takes the commit by moving its submodule's pointer.
    The session reports each checked commit to the reviewing session, which reads it, pushes it and
    reads its run; it does not push. The rules are NORM.md's, among them tests that need no window
    and no GPU, the commit's form, a failing test before a mend, a picture on a white ground with a
    title where a thing is seen, any GPU program through the lock of N 7.9 with a waiting file, and
    caches and work folders of its own (N 7.10).

6. **The surface response is chosen by a room against its reference, not here.** The module may hold
    both engines' responses as functions; which one both engines light by is settled in the kernels'
    move by a room read against its traced reference, and the module follows that result.

7. **The module is agnostic enough that a stranger binds it in an engine of their own from its
    README alone (2026-11-18 17:28).** It asks a README section, Binding it in your engine, with
    every interface the module declares, the conventions it stands on and the smallest binding that
    works, a small host in the tests that implements those interfaces with no engine and that the
    section's steps are run against, a test that fails where the library references an engine, a
    window or a graphics API, the form in the Tools module's ReferenceTests.cs, and no engine's name
    in a public member or its summary. The two engines appear in the README as examples. A public
    shape that fits the two engines alone is named in a Reply before it changes.

8. **The package id and the assembly are 3DEngine.Materials and the namespace stays Materials
    (2026-11-18 17:28).** The prefix gives a unique name. A package is published when the time is
    right and on the owner's word, for a reader who takes the module alone. The engines keep taking
    the module as a git submodule, compiled with them and carried inside each engine's one package.
    Folders and project file names stay.

## Replies

Item 10, the measured fits, in the commit carrying this line. `MaterialSound.LossFactor` is the
energy a body loses in a radian over the energy it holds, optional in the file as `lossFactor` and
refused where it is not above zero or not finite, so a file written before it reads as it did.
`PublishedLoss` holds thirty rows from Irvine's damping tables, Table 7 for building materials and
Table 2 for metals, each naming its table, a range kept as its two ends with the geometric mean as
the value, and the wave of the metals, flexural or longitudinal, since a metal's loss differs by it.
Building rows state no wave. Gypsum board and glass carry the name of the sound row they belong to,
and `ForSoundRow` finds them, while concrete, tile and the concrete block wall have no published row
that matches, so they stay not given. `PublishedMetals` holds Filament's eight F0 colors in sRGB
with their linear form, and `PublishedRoughness` the six Ngan fits with the GGX alpha the module's
own least squares fit of the lobes gives each, an alpha near 0.95 of the Beckmann slope, the fit
being the module's and not the source's. The sheet `2026-12-02-item-10-published-metals.webp` reads
the metals and the fitted roughness on spheres. Acoustics may take `ForSoundRow` and drop its own
table row by row where the names match.

Item 9, the BC6H encoder, in the commit carrying this line. `Ktx2Writer.EncodeHdr` writes a picture
of halves as a KTX2 file of unsigned BC6H blocks, vkFormat 143 with the model 133 descriptor, one
sample whose stored length is 127, flagged as a float with the limits of an unsigned float's range,
and `scripts/textures.py --encode ... --format bc6h` writes the same bytes, held by two references,
`hdr-bc6h.ktx2` of 22 by 18 and `hdr-odd-bc6h.ktx2` of 7 by 5, so one whose sides halve unevenly is
read. Each level is the box mean of the one above in linear light, summed in the script's order as
doubles with no fused multiply and the shares of an uneven side whole numbers. A negative or
not-a-number value is written as zero and one past 65504, infinity too, as 65504. The limit is that
only one mode is written, the one subset of two ten bit endpoints with indices of four, so a block
of two lines of colors keeps the error of one and no delta or two-subset mode is used. The error is
taken on the half-float bits, which run near a logarithm of the light, so a dark texel counts as a
bright one of the same ratio, and the endpoints are fitted as BC1's are, by integer power iteration
and least squares. `PictureQuality.PsnrHdr` is the figure, taken on x over one plus x with a peak
of one, since a byte's peak does not apply to a range that reaches 65504, and the test holds the
reference picture above 26.7 dB. The picture under `.github/assets/readings` shows it at 27.19 dB
over a sun above a dark ground, 42.47 dB without the block of special values in its corner, and
each level's figure. The decoder of the previous commit reads what the encoder writes, and the
script's own decode, the port of bcdec's, agreed with the module's on all 192 blocks of a scene.
Item 9 is closed here.

Item 9, the BC6H decoder, in the commit carrying this line. `PictureFormat.Bc6h` and `Bc6hSigned`
are appended after `Bc3`, so the numbers before them are kept. A texel of BC6H is three
half-precision floats, so `Texels.Decode` refuses it and names `Texels.DecodeHdr`, which gives four
halves a texel with an alpha of one, as `Ktx2.DecodeHdr` does for a level. `Ktx2` reads vkFormats 143
and 144. The decoder is the arithmetic of bcdec's, the fourteen modes with their layouts, the
two-subset partitions and anchors checked equal to the table in bcdec.h, the delta transform and the
fix-up index bits, and a reserved header giving zero. Pillow's BC6H is not a reference to hold it
to: its unsigned decode is the half clamped to 0 to 1 and floored to 255 with a few texels a level
off, and its signed decode is wrong for negative values, for negative zero and for the smallest
ones. So `scripts/blocks.py` carries a Python port of bcdec's decoder and `blocks.json` holds its
half bits for 32 cases, every mode, every partition of the two-subset modes, the reserved headers
and a cropped picture, for both formats, and the tests hold the module to them bit for bit. The
unsigned cases are also read against Pillow, within one level, as the 8-bit value of each half. The
picture under `.github/assets/readings` shows each of the fourteen modes as the module decodes it,
as Pillow decodes it and as their difference, where 6140 of 6144 texels are equal and 4 are one
level apart. I could not compile bcdec.h here, so the port was written from its source and its
tables were compared by parsing, not by running it. The encoder follows in its own commit.

Item 9, BC3, in the commit carrying this line. `PictureFormat.Bc3` is appended after `Bc7`, so the
numbers of the formats before it are kept. `Texels` decodes it as Pillow's decoder does, against 48
blocks of `blocks.json` in three cases, the alpha as a BC4 block and the color as a BC1 block that
is always read with four colors, even where its first endpoint is the lesser, which a BC1 block
reads with three. `Ktx2` reads vkFormats 137 and 138, and the writer writes them with the BC3
descriptor, the alpha sample at bit 0 and the color at bit 64, in the script and in `Ktx2Writer`
byte for byte, for sRGB and linear. Five tests hold it: the writer against the references
`modes-bc3.ktx2` and `odd-bc3.ktx2`, the script's two references and a ramp whose alpha runs through
every level in both color spaces, since the reference pictures' alpha is zero or 255 and would not
read the alpha half's middle levels, the file at the size of the BC7 file's blocks, the ramp's alpha
within 4 of the source and its color equal to BC1's, and the reference picture's alpha exact. On the
ramp BC3 reads 27.78 dB in color and 40.93 dB in alpha in 256 bytes, BC7 34.72 and 45.47 dB in the
same, and BC1 27.78 dB with its alpha lost, in 128. The picture under `.github/assets/readings`
shows the ramp from the source, BC3 and BC1 beside the alpha's error. BC3 is no smaller than BC7, so
it earns its place by an alpha and color that need not share endpoints, which BC7's modes 4 and 5
also give, and a picture held to the best figure still takes BC7. BC6H next with its decoder first,
a commit each.

Item 9, BC1, in the commit carrying this line. The writer takes `PictureFormat.Bc1Rgb` and writes an
8-byte block of two 565 endpoints and 2-bit indices, in the script and in `Ktx2Writer` byte for
byte, for sRGB and linear, vkFormat 132 and 131 with the BC1 RGB descriptor, and `Ktx2` reads them
back. A block's endpoints are fitted along the principal axis of its colors, ordered so the
four-color palette is the one used, and refitted once by least squares from the indices the first
fit chose, in integers where it can be and in doubles with the four plain operations where it
cannot, so the two languages agree. Five tests hold it: the writer against the script on five
pictures in both color spaces, the script's two references `modes-bc1.ktx2` and `odd-bc1.ktx2`
(the second 12 by 10, so the edge blocks are read), the file at half the size of the BC7 file's
blocks, a flat block never written with index 3, which would be the transparent black, and the
figures, 43 to 45 dB on a smooth tile, 20 to 21 dB on the reference picture, which BC7 holds above
45. On the reference picture of sixteen blocks the whole reads 20.55 dB in 128 bytes against
BC7's 46.55 dB in 256. The picture under `.github/assets/readings` shows each block's figure
beside the source and the error. Two things the figures show that I have left, as with BC7's flat
block. The four blocks of three colors off a line read 14.72 dB against BC7's 52.90, since four
colors on one line cannot hold three, so such a picture is BC7's and not BC1's. And a flat block of
100, 170 and 50 comes back at 49.89 dB and not exactly, from the 565 endpoints, an error of 32 in
a channel, where an exhaustive search of the endpoints for a flat block would find a nearer pair.
Either is a change of the script's bytes as well, so the next encoder change should read them. BC1
is the half-size format and BC3 is 16 bytes, the same size as BC7, so it earns its place by
holding an alpha and not by size. BC3 next, then BC6H with its decoder first, a commit each.

Item 9, the figure per mode, in the commit carrying this line. `PictureQuality` gives the peak
signal to noise ratio of a decoded picture against its source, `Psnr`, over as many channels as
the format keeps, and `Bc7ByMode`, which reads each block's mode from its first byte and gives the
count of blocks written in each of the eight modes with the figure of their texels alone. The
writer's bytes are unchanged and still the script's. On the reference picture of sixteen blocks the
four three-color blocks are written in mode 1 at 54.15 dB, the eight of gradients and empty ground
in mode 6 at 55.40 dB and the four of the leaf's cut edge in mode 7 at 41.60 dB, 47.05 dB over the
whole, and the BC5 of its red and green and the BC4 of its red reach 44.61 and 42.18 dB. The tests
hold each a half decibel under, the block counts exactly, and the figure's own arithmetic at the
values worked by hand, an error of one in every channel at 48.13 dB and an error of two, the
script's threshold for trying another mode, at 42.11 dB. The picture under `.github/assets/readings`
outlines each block with its mode beside the source and the error. Two things the figures show that
are not decided here. Mode 7 is the weakest, at 41.60 dB against 54 and 55, which is the blocks it
is tried for, where mode 6 holds an edge worse than 42 dB, so it is the best of the two and not a
good one, and its endpoints are the place a better partition search would pay. And a flat opaque
block of 200, 100 and 30 comes back at 49.38 dB and not exactly, an error of about one in a channel
where mode 6's endpoints could hold the color, so a flat area of a picture is not reproduced as the
decoder could give it. Either is a change of the script's bytes as well, and the writer is held to
them, so I have left both and name them as the first things the next encoder change should read.
BC1 and BC3 come next, then BC6H with its decoder first, a commit each.

Item 8, volume, in the commit carrying this line. `KHR_materials_volume` is read as the extension
defines it. `MaterialDescription` gains `Thickness`, defaulting to zero for a thin-walled surface,
`AttenuationDistance`, defaulting to infinity, and `AttenuationColor`, defaulting to white, and
`Problems` refuses a thickness under zero, a distance of zero or under and a color channel outside
zero to one. `PictureRole` gains `Thickness`, linear, which glTF keeps in the green of the
thickness picture. The material file has all three, leaving the distance out where it is infinite
since JSON has no infinity, and reading it back as infinite. The import reads both factors, the
color and the texture, and `MaterialMeans` carries the thickness's mean alone, since the medium's
attenuation is a property of the medium and a mean of it names nothing. The response is
`AttenuationCoefficient`, minus the logarithm of the color over the distance per channel, and
`VolumeTransmittance`, the color raised to the path over the distance, which is the extension's
`c^(x / d)`. Each is read against the extension's formulas at points worked by hand, the color
itself at a path of one distance, the coefficient of a half at two meters being ln 2 over 2, paths
adding as their transmittances multiply, a thin wall and a clear medium passing everything, and a
channel of zero absorbing everything once there is a path. A quadrature reaches the number by
another way, the share of a free flight that outlasts the path under the exponential density
sigma e^(-sigma s), summed by the midpoint rule, at three colors, distances and paths, and it meets
the closed form within 1e-4. Three choices are mine and are disputable. First, the module has no
transmitting lobe, so volume is the description, the file, the import and two functions an engine
multiplies onto the light it lets through the surface, and not a lobe of `HitShares`. Second, the
thickness is the mesh's and is not scaled by a node here, since the module sees no node, and the
engine scales it where it binds the material, as the extension says. Third, the sheet draws an
unrefracted sphere over a backdrop with the geometric chord of each ray as the path, the estimate
the extension's thickness makes, since a refracted path is the engine's to trace and the extension
prefers it over the thickness where it has one. The sheet is
`2026-12-02-item-8-volume.webp`, an amber medium above and a teal one below at attenuation
distances of 8 to 0.125 meters, a pale tint of the color at a long distance and deepening as the
distance shortens, the center, where the chord is longest, always the deepest. This is the last
lobe of item 8. The strict build is clean on the tree committed with 276 tests passing
(`dotnet test Materials.Tests`).

Item 8, specular, in the commit carrying this line. `KHR_materials_specular` is read as the
extension defines it. `MaterialDescription` gains `SpecularStrength`, defaulting to one, and
`SpecularColor`, defaulting to white, with no upper bound on either since the extension states none
and a value over one is how a material takes a stronger or tinted highlight than its index of
refraction gives, and `Problems` refuses a value under zero. `PictureRole` gains `SpecularStrength`,
linear, which glTF keeps in the alpha of the specular picture, and `SpecularColor`, sRGB, in its
red, green and blue, so the layout rule that a color fills the three together and takes a
one-channel role in alpha holds without a new rule. The material file has both, the import reads
both factors and both textures, and `MaterialMeans` carries the strength's mean alone, since
nothing the module gives reads a mean of the color. The response is `DielectricF0`, the reflectance
times the color held to one in each channel and then times the strength, the clamp before the
multiply as the extension has it, `F0` with the two arguments more, which leaves a metal as it was,
and `F90`, the strength for a dielectric and one for a metal, mixed by the metallic. Each is read
against the extension's formula at points worked by hand, a color of 40 and one of 400 on a
strength of 2 both giving 2, which a clamp after the multiply would not, a strength of one with a
white color giving the reflectance that was, a metal untouched, and `HitShares` at a strength of
zero giving a dielectric no highlight and all its paint as diffuse. The split sum is linear in the
reflectance at normal incidence and at a grazing angle, so the glossy share is f0 times the scale
plus f90 times the bias, and a quadrature of the lobe with Schlick's Fresnel between the two, at
four points of roughness, eye cosine, f0 and f90 with f90 from 0 to 2, meets it within 0.01. Three
choices are mine and are disputable. First, `HitForm.Lobe` sets the specular aside as it does the
reflectance and keeps the dielectric at 0.04, since that form is for a ray whose hit is a probe's
and the strength and color are a material's own. Second, the diffuse stays the module's weight per
channel, the paint times one minus the glossy share, where the extension weighs it by one minus the
largest channel of the Fresnel, so a tinted color takes diffuse from the channels it reflects
least and not from the one it reflects most, and a white color gives the two alike. Third, the
energy compensation is applied at the mixed reflectance at normal incidence, so a strength under
one lowers the light it returns with the highlight and a strength over one raises it. The sheet is
`2026-12-02-item-8-specular.webp`, a teal dielectric of roughness 0.3 at strengths 0 to 3 above,
the highlight absent at none and growing with the strength, and below it at a strength of one the
colors white, red, amber, green, sky, blue and gray, the highlight taking each tint. The strict
build is clean with 259 tests passing (`dotnet test Materials.Tests`).

Item 8, anisotropy, in the commit carrying this line. `KHR_materials_anisotropy` is read as the
extension defines it. `MaterialDescription` gains `AnisotropyStrength`, zero to one and defaulting
to zero, and `AnisotropyRotation` in radians, with `PictureRole.AnisotropyX`, `AnisotropyY` and
`AnisotropyStrength`, all linear, in glTF's red, green and blue of one picture, and a layout rule
that the X and the Y stand together as the normal's do. The material file has both factors, the
import reads them and the texture, and `MaterialMeans` carries the strength's mean alone, since
directions of opposite ways average to none. The response is `AnisotropicAlphas`, the alpha across
the roughness squared and the alpha along it mixed toward one by the strength squared,
`AnisotropicDirection`, the texel's red and green made a unit and turned by the rotation with the
tangent as the fallback for a texel of none, `AnisotropicDistribution` and `AnisotropicVisibility`
in the frame with X along the stretch, and `AnisotropicLobe`, their product. Each is read against
the extension's formulas by hand, the distribution along the normal, the tangent and the bitangent
and the alphas and directions at points worked out, and with equal alphas against the isotropic
distribution and visibility, a strength of zero giving the isotropic lobe. Two choices are mine
and are disputable. First, the visibility is not clamped to zero and one as the extension's
reference code has it. The clamp cut the lobe's albedo at a roughness of 0.3 and an eye cosine of
0.2 to 0.25 where the isotropic lobe has 0.915, so a strength of zero would not have been the
isotropic lobe and the integral would not have met the table; without it the quadrature of the
lobe at no strength meets the split sum's table within 0.01 at three points, and the remarks of
`AnisotropicVisibility` say so and a test holds a visibility past one. Second, the light from all
around has no direction along the surface, so `HitShares` takes the strength as one more trailing
defaulted parameter and reads the base's shares at `AnisotropicRoughness`, the square root of the
root mean square of the two alphas, not at the roughness the extension suggests for a prefiltered
environment. I measured the albedo of the lobe by a quadrature of 400 polar by 360 azimuthal steps,
at roughnesses 0.15 to 1, strengths 0.25 to 1, eye cosines 0.9, 0.5 and 0.2 and five orientations
of the eye to the stretch, against the table read at four candidate roughnesses. The isotropic
albedo at the rms roughness is within 0.034 of the orientations' mean everywhere and within 0.01 at
a strength of a half or under from a roughness of 0.5, where the base roughness is off by up to
0.46 and the geometric mean of the alphas by up to 0.43, both at a strength of one. What no
isotropic lobe holds is the spread across the orientations, up to 0.27 at a grazing eye, which a
lamp's lobe has and the share of the light from all around cannot, and the remarks say so. Six of
those points are tests within 0.036. The sheet is `2026-12-02-item-8-anisotropy.webp`, a gold metal
of roughness 0.35 at strengths 0 to 1, the tangent running round the sphere's vertical axis, the
highlight a round spot at none that stretches into a band along the brushing as the strength
rises, and below it the same turned a quarter, the band standing along the meridian. The strict
build is clean with 243 tests passing (`dotnet test Materials.Tests`).

Item 8, sheen, in the commit carrying this line. `KHR_materials_sheen` is read as the extension
defines it. `MaterialDescription` gains `SheenColor`, each channel zero to one and defaulting to
black, and `SheenRoughness`, zero to one and defaulting to zero, with `PictureRole.SheenColor`, a
color role that fills red, green and blue and makes its picture sRGB as the base color and the
emissive do, and `PictureRole.SheenRoughness`, linear and in the alpha of the sheen color's picture
where glTF keeps it, or in a picture of its own. The material file has `sheenColor` and
`sheenRoughness`, the import reads the two factors and the two textures, and `MaterialMeans` carries
both means as trailing defaulted parameters. The response is `SheenDistribution`, Charlie's
`(2 + 1/α) sin^(1/α)(θ) / 2π` with α the roughness squared, `SheenVisibility`, Neubelt's
`1 / (4(nl + nv - nl nv))`, `SheenLobe`, their product, `SheenAlbedo`, the lobe's cosine weighted
integral over every light, and `SheenScaling`, one less the color's largest channel times the
albedo, which the base keeps, the smaller of the two at the eye's angle and the light's for a lamp
as the extension has it. The albedo is a 33 by 33 table on the grid of the split sum's, built by
the midpoint rule over the half plane doubled, 96 polar steps by 48 azimuthal, and read bilinearly.
`HitShares` takes the color and the roughness as two more trailing defaulted parameters, scales the
base's shares by the albedo's complement, adds the color times the albedo to the glossy one, and
then lets the coat lie over both. Each is read against the extension's formulas by hand, the
distribution and the visibility at points worked out, and the albedo by an independent quadrature of
1500 polar by 720 azimuthal steps at roughnesses 0.3, 0.6 and 1 and angles of cosine 0.9, 0.4 and
0.1, each within 0.01 of the table's. The lobe is not normalized and its integral passes one for an
eye within a cosine of 0.05 of the horizon at a roughness under 0.3, to 1.8 at the table's corner,
so the albedo is held to one there and the remarks and a test say so. A white diffuse base and a
white metal under a full sheen, with or without a coat, keep at most 1.01 of the light across the
grid of both forms. The sheet is `2026-12-02-item-8-sheen.webp`, a dark blue and a dark red
dielectric of roughness 0.7 each bare and under a sheen of roughness 0.1 to 1, a thin bright rim
toward the light at the low roughnesses that widens and softens over the whole sphere as the
roughness rises. The strict build is clean with 219 tests passing (`dotnet test Materials.Tests`).

Item 8, clearcoat, in the commit carrying this line. `KHR_materials_clearcoat` is read as the
extension defines it. `MaterialDescription` gains `Clearcoat` and `ClearcoatRoughness`, both zero to
one and defaulting to zero, with `PictureRole.Clearcoat` and `ClearcoatRoughness` for the red of the
extension's texture and the green of its roughness texture, linear, so one image holding both is
one picture. The material file has `clearcoat` and `clearcoatRoughness`, the import reads the two
factors and the two textures, and `MaterialMeans` carries both means as trailing defaulted
parameters. The coat's normal texture is not read and the remarks of the import and of
`ClearcoatShares` say so, the coat taking the base's normal. The response is
`ClearcoatWeight`, the factor times Schlick's Fresnel at the fixed 0.04 of an index of 1.5, the
cosine being the half way's for a lamp and the normal's for light from all around, `ClearcoatLobe`,
GGX times Smith's visibility at the coat's alpha with no Fresnel, and `ClearcoatShares`, which
gives the layers below one less the weight and the coat the weight times
`DirectionalAlbedo(coatRoughness, nv)`. That second form is the lobe's integral with a Fresnel of
one, which is the integrated split sum's scale and bias together, so no new table is made.
`HitShares` takes the coat as two trailing defaulted parameters, multiplies both its weights by
what the layers below keep and adds the coat's share to the glossy one, white, in both forms.
Each is read against the extension's formulas by hand (0.04 head on, one at a graze, 0.07 at a
half, in the weight) and the lobe by a CPU quadrature with no table and no sampling, the light's
polar angle in 1500 steps and its azimuth in 720, at roughnesses 0.3, 0.6 and 1 and angles of
cosine 0.9 and 0.4, each within 0.02 of the table's albedo. A white diffuse base and a white metal
under a full coat keep at most 1.01 of the light across the grid of both forms, and the coat's
share never lifts a base above what the base kept times the layers' share plus the weight. The
extension's second pass of the base's light up through the coat is not followed, as it does not
follow it either. The sheet is `2026-12-02-item-8-clearcoat.webp`, a red dielectric of roughness
0.6 and a gold of 0.8 each bare and under a coat of roughness 0.03 to 0.8, whose highlight is small
and sharp over the dull base and widens and fades with the coat's roughness. The gold's base is
bright through the compensation, which makes its coat the harder to see. The strict build is clean
with 200 tests passing (`dotnet test Materials.Tests`).

The chains' means, in the commit carrying this line, item 7. Each level averages what its
texels mean. An sRGB picture's RGB is averaged in linear light, through a table of the byte's light
to 2^-24 and a table of the thresholds between bytes found by bisection, so no `pow` is called and
the script and the writer give the same bytes; its alpha is averaged as stored. A linear picture is
still the mean of its bytes. A normal map's levels sum the unit vectors from the top level down in
doubles, keep the mean length `r`, renormalize and rebuild Z as BC5 and the GPU do, with a flat
normal where `r` is at most 1e-12. The length is carried into roughness by the von Mises-Fisher
relation, `kappa = r (3 - r^2) / (1 - r^2)` and `alpha'^2 = alpha^2 + 2 / kappa`, with the 2 the
Beckmann `alpha^2 = 2 sigma^2` fit read earlier, so a surface map whose normal map is given is
widened in its green channel level by level, `Ktx2Writer.EncodeSurface` in the library and
`--normal` in `scripts/textures.py`. `Encode` takes the new means for BC5 and for BC7 sRGB without
a change of signature. The writer reproduces the script's bytes on every reference, which were
regenerated (`gradient-albedo`, `modes-albedo`, `odd-albedo`, `modes-bc5` and the sample's three),
with `bumps-bc5` and `bumps-surface` from a 12 by 10 bump map added. Read against a supersampled
sphere at distance, 16 by 16 a pixel, lit by one light, with the sphere's texels about 3.7 a pixel
at its middle and the levels read two down, the rms to the supersampled picture in linear light is
for a navy and cream checker with flat normals 0.0957 before and 0.0086 after, for a red with
bumps at a roughness of 0.35 0.0310 before and 0.0241 after, and for the checker with the bumps
0.0901 before and 0.0314 after. The old chain turned the checker blue-gray and darker since it
averaged the encoded bytes, which is the largest of the three. The widening was read in a test
against the lobe of the bumps seen together, a tilt of 0.3 at a roughness of 128, where the
widened level's lobe misses by under 0.8 of the plain one's. The widening is the model's, which
treats the bumps under a level as one von Mises-Fisher spread, so a bump pattern that is not
isotropic is widened alike in both directions; that is left. The bumps-only sphere keeps an rms of
0.0241, the shading of the bumps themselves not being something a level can hold. The
sheet is `2026-12-02-item-7-spheres.webp`. The strict build is clean with 188 tests passing
(`dotnet test Materials.Tests`).

The response's energy in the commit carrying this line, item 6. A white furnace read per lobe, by
quadrature over the hemisphere against the importance sampled integral. Lambert keeps exactly what
it is given. The specular lobe at a Fresnel of one keeps 0.999 at a roughness of 0.2, 0.991 at 0.3,
0.968 at 0.4, 0.916 at 0.5, 0.627 at 0.75 and 0.307 at one, head on, and the loss differs with the
angle. Burley's term is not held to one either, 0.69 at a roughness of 0.1 and a cosine of a tenth,
0.98 head on, and 1.38 at one slanted, which is left as it stands and read by a test, since a
renormalized Burley changes what an engine's lights give. Karis's fit is no measure of the loss,
its scale and bias summing to the same share at every angle by the way it is written, 0.45 at a
roughness of one against the integral's 0.307. So `SurfaceResponse.DirectionalAlbedo` reads the
share from a 33 by 33 table of `SplitSumIntegrated`, built on first use, which is within a percent
of the integral between its nodes, and `SurfaceResponse.EnergyCompensation` is Turquin's
`1 + f0 (1 / E - 1)` as Filament applies it, which brings a white surface back to one to the
quadrature's error and a darker one part of the way, read against the same sum at five
reflectances, three roughnesses and three angles. `HitShares` takes `multipleScattering`, on where
it is not given, so the response keeps its energy and the rough metal reads as the furnace says; on,
it reads the table for the share and multiplies the glossy by the compensation, and given as off it
reads Karis's fit as the forms stood, for an engine to set against it. What the compensation adds
to a white lobe is 1.09 at a roughness of 0.5, 1.59 at 0.75 and 3.25 at one, head on, and 1.11,
1.18 and 1.32 at a cosine of a tenth, the loss there being smaller since the shadowing takes the
light the angle would lose. A gold of reflectance 1.0, 0.77 and 0.34 takes 3.25, 2.74 and 1.77 at
one head on, and a dielectric of 0.04 takes at most 1.09, so the red barely moves. The compensation
was not read against Heitz's random walk through the microfacets, which would give the angle's shape
and is not done here, only against the loss the lobe has. The spheres were retaken as a sheet with
a title, the roughness across the top, a label to each row of before and after, dielectric and
metal, and under the columns the loss and the factor, `2026-12-02-item-6-spheres.webp`. The strict
build is clean with 182 tests passing (`dotnet test Materials.Tests`), the furnace tests written
after the code.

The wall rows of item 5 in the commit carrying this line, `PublishedReduction` and `ReductionRow`,
two walls whose figures the Acoustics module's session sent with their sources: a gypsum board stud
wall of two 16 mm type X boards on 65 mm steel studs, 0.097 m thick, from the National Research
Council Canada's report IRC-IR-761, and a bare 140 mm slotted concrete block wall, 0.14 m thick,
from Warnock's Table I in the Journal of the Acoustical Society of America 94(5). Each gives the
bands 63 to 4,000 Hz as the one-third octave at an octave's center, the 8,000 Hz band not given,
and no density for the block. Both sources are primary tables, so no secondary page is named. The
figures were read by Acoustics' session and not read again here, which the type's remarks say. Glass, timber and hollow brick have no row, as Acoustics found no free table by
band. The strict build is clean with 174 tests passing (`dotnet test Materials.Tests`), the test
for the rows written after them.

Item 5 in the commit carrying this line, `BandValues`, `MaterialSound` and `MaterialBody`, read and
written as the optional `sound` and `body` parts of the material file, which refuses a part with a
field missing or unknown. `PublishedAbsorption` holds four absorption rows read from the Sengpiel
Audio page (water or ice surface, carpet on concrete, concrete or tile, glass of a quarter inch),
each giving the 125 to 4,000 Hz bands only, the 63 and 8,000 Hz bands marked not given, and its
`ToBandValues` refuses where one is. No sound reduction row is in the table, since none was read
from a checked source, and plasterboard, hollow brick, solid timber and grass wait for the figures
Acoustics' session sends. The code was written before its tests, so no test failed first. The
strict build is clean with 172 tests passing (`dotnet test Materials.Tests`).

The C# encoder's fourth and last step in the commit carrying this line, sides of any length. A level
is halved to half of each side rounded down by Pillow's box resampling as its `precompute_coeffs`
and `normalize_coeffs_8bpc` give it, each output texel's weights normalized and turned into fixed
point of 22 bits and summed with a half before the shift, across and then down, so a side that
halves unevenly gets the script's texels, and one that halves whole gets the `(a + b + 1) >> 1` it
got before. It writes the script's bytes for a drawn 12 by 10 picture whose levels are 6 by 5, 3 by
2 and 1 by 1, `references/encoder/odd-albedo.ktx2`, and keeps the other references' bytes. The test
failed first, the writer refusing the sides. The writer is whole, BC7 in modes 6, 1 and 7, BC5 and
BC4, for a picture of any size. The strict build is clean with 150 tests passing (`dotnet test
Materials.Tests`).

The C# encoder's third step in the commit carrying this line, BC5 and BC4 in `Ktx2Writer`, `Encode`
with a format, BC5 of a picture's red and green as a normal holds them and BC4 of its red as a depth
does, each block its high value first as the script's `bc4_block` writes it, and their data format
descriptors. It writes the script's bytes for the drawn picture in both, `references/encoder/modes-
bc5.ktx2` and `modes-bc4.ktx2`, which `scripts/textures.py --encode` with `--format bc5` or `bc4`
writes, its BC4 reading red where the build reads a depth's one channel. The tests failed first at
the build. The strict build is clean with 149 tests passing (`dotnet test Materials.Tests`).

The C# encoder's second step in the commit carrying this line, modes 1 and 7 in `Ktx2Writer`, ported
from the script's functions. It writes the script's bytes for a drawn 16 by 16 picture whose top
level holds blocks of modes 1, 6 and 7, `references/encoder/modes-albedo.ktx2`, which
`scripts/textures.py --encode`, a raw picture written as it is with its levels, neither bled nor
cut, writes from `source/modes.rgba`, and for Modeling's whole carpet of 1024 by 1024, its blocks of
mode 1 among them, the same bytes from both in 2.21 s in C#. The one block that parted first, a 2 by
2 level's in mode 7, ranked two partitions both nearly on their lines in the other order, since
Python's `sum()` of floats compensates each addition by Neumaier's method, which the writer's sums
do as well. The test failed first on those bytes. The strict build is clean with 146 tests passing
(`dotnet test Materials.Tests`).

The C# encoder's first step in the commit carrying this line, `Ktx2Writer.Encode`, BC7's mode 6 and
the plain chain of levels for sides that are powers of two, ported from the measured trial. It
writes the script's bytes for a drawn tile of 16 by 16 whose blocks are all mode 6's, the reference
`references/encoder/gradient-albedo.ktx2` the script writes from `source/gradient.ppm`, which a
second test holds the script to where Python and Pillow run. Its files name `build/textures.py` as
their writer, as the script's do, so the bytes stay one. Modes 1 and 7, BC5 and BC4 and odd sides
are each a later step. The tests failed first at the build. The strict build is clean with 144 tests
passing (`dotnet test Materials.Tests`).

Handoff, for a session that takes the module up again. The module holds a material's description in
glTF's terms with its file of its own and its import from glTF, the pictures' roles, layouts and
color spaces, a KTX2 reader and decoders of RGBA8, BC1, BC4, BC5 and every mode of BC7, a material's
means through `IMaterialFiles` with the engine's `Decode` for PNG or JPEG, the one prototype table,
the surface response's terms with both hit forms and the integrated split sum that RadianceCascades'
table is held to, a texture collection's manifest read in C#, and `scripts/textures.py`, the one
encoder of BC7 modes 6, 1 and 7, BC5 and BC4. Modeling and Vegetation still take from it the
encoder, rebuilding their sets by the commands of the Reply on the BC7 start vector, Modeling its
material import, dropping its `Look` for `MaterialImport.FromGltf`, and Vegetation
`TextureCollection` in place of its manifest parser. A fresh session reads AGENTS.md, this file's
head, its Decisions and the newest Replies down to this one, then README.md and CHEATSHEET.md, and
restores first and builds and tests with no lock, since neither opens a device (NORM.md, N 7.9).

The C# encoder measured and held, not built, until the owner or an engine needs textures made at run
time. BC7's mode 6 ported in a throwaway test with the script's arithmetic in its order writes all
65,536 blocks of Modeling's carpet at its top level as the script does, 0 differing, at 0.0124 ms a
block against the script's 0.12 on a quiet machine, and Pillow's halving of a level is two passes
each rounding half up, `(a + b + 1) >> 1` across and then down, which 1,048,576 of 1,048,576
channels of the carpet's second level match, so a C# encoder writes the script's bytes for sides of
even length, an odd side taking Pillow's general box coefficients, unmeasured. The proposal as it
stands is `Ktx2Writer.Encode(rgba, width, height, role)` for BC7 in sRGB or linear, BC5 and BC4 with
the plain mip chain, about 700 lines with 200 of tests, held to a reference the script writes from a
drawn tile, the recipes staying in Python.

The second of the next three in the commit carrying this line, `TextureCollection.Read`, a
collection's `textures.json` read in C# to its entries, each a `TextureEntry` of its `TextureKind`,
its albedo, normal and surface as pictures in a folder of its name beside the manifest or in its
`waiting` folder, a bark's depth beside them, its size, its mean color decoded to linear light, its
mean surface, its leaf boxes and a tile's repeat in meters, and `TextureEntry.Description()`, the
material it stands for with factors of one and a cut-out kind masked. Vegetation's `TreeTextures`
then drops its `Listed`, the parser of the manifest's entries, and its `TreeTextureSet` is
`TextureEntry` or a record over it, its `MeanColor` the entry's in linear light where it decoded it
through `TreeSpecies.Srgb` and its `LeafBoxes`, `MeanSurface`, `Size` and `Depth` the entry's. It
keeps what reads files, the assembly's embedded sets by `Open`, a folder added at run time by `Add`
with its check that the three files are there, and `Find` by name, since the module gives paths and
opens nothing. The tests failed first at the build, the types being absent. The strict build is
clean with 140 tests passing (`dotnet test Materials.Tests`).

The first of the next three in the commit carrying this line, the known limit closed. A surface
whose kind is not cut out was bled by its own alpha, its translucency, so its texels that let
nothing through took the occlusion, roughness and metallic of those that do. The mip chain bleeds a
surface only where the leaves' cover stands in for its alpha, as a leaf atlas's and a grass card's
does, and the albedo as it did. The test of a tile whose top half's roughness of 30 lies over a
translucency of none and its bottom half's 220 over all of it failed first, the top half coming out
at 220, and holds 30. No set of either collection has such a surface, so their bytes stand, the
sample's held by its test, and the README's Known limits section, whose one line this was, is gone.
The strict build is clean with 133 tests passing (`dotnet test Materials.Tests`).

The third of the three in the commit carrying this line, `MaterialImport.FromGltf`, a glTF's
materials read into descriptions, from its JSON or from a root already parsed with a material's
index, taking over the material work of Modeling's reader. It reads what that reader reads, glTF's
defaults with a metallic and a roughness of one, the emissive factor times
`KHR_materials_emissive_strength` as `Unitless`, the alpha mode and cutoff, double-sided and the
base color, metallic-roughness, normal, occlusion and emissive textures, an image in a data URI
giving no picture, and adds `KHR_materials_ior` as the reflectance and
`KHR_materials_diffuse_transmission` with its texture's alpha. Roles of one image are one picture
where their channels do not meet, so an ORM texture is one picture of occlusion, roughness and
metallic. Modeling's reader then drops its `Look` and the `Image` inside it and calls the import
with its root, the material's index and the file's path, keeping its `Joined` for its buffers. Three
things it does change for Modeling's files. A factor out of glTF's range is refused with the rule
where the reader clamped it, an alpha mode glTF does not name is refused where the reader took it as
opaque, and an image whose path holds a space keeps its picture where the reader dropped it. The
tests failed first at the build, the type being absent, and the test of a rooted image's path came
with its mend in the same pass. The strict build is clean with 132 tests passing (`dotnet test
Materials.Tests`).

Mode 5 measured and left out. A trial of it, one subset with seven-bit color and eight-bit alpha
ends each on indices of its own, its bits checked against Pillow, was set against modes 6 and 7 with
the best kept for each block of 64 by 64 texels. On lettering over a see-through ground modes 6 and
7 give 35.75 dB in color and 35.42 in alpha and mode 5 adds nothing, 0% of the blocks taking it, and
on a smooth see-through glass whose color runs one way and its opacity another mode 6 alone gives
50.85 and 46.37 dB and 0% take mode 5. Its one line of color loses more where strokes cross a varied
ground than its finer alpha gains, and mode 7 holds the see-through ground where it needed help, so
the module carries no mode 5.

The second of the three in the commit carrying this line, BC7's mode 7 for a block with alpha.
Measured first, Vegetation's leaf sets decoded and encoded again come back at 63 to 68 dB, which
measures nothing, their blocks being mode 6's lines already, and its manifest records their first
encoding from the sources at 29.6 to 35.7 dB, the silver birch at 46.1. A drawn atlas of leaves with
veins and a gradient, cut out and bled as the build bleeds them, gave 32.46 dB over its visible
texels' color with mode 6 alone, its alpha at 56.43. A block that is not opaque throughout whose
mode 6 error passes a mean of 4 a channel is tried in mode 7's two subsets with alpha, each end five
bits a channel and a bit of its own, of the two partitions whose texels lie nearest the lines
through them in RGBA, and kept where mode 7 holds it closer. The atlas's visible color goes to 44.20
dB and its RGBA from 28.35 to 34.26, its alpha to 47.67, far inside what a cutoff of one half reads,
and lettering over a see-through ground goes from 27.22 to 35.93 dB over RGBA, its alpha from 23.49
to 34.99, before mode 5 is tried. A block tried in mode 7 costs about 13 times what mode 6 alone
does, measured under a load of 28 that slowed every timing alike. As an estimate and no measurement,
Vegetation's leaves rebuilt from their sources should rise by about the drawn atlas's 6 dB over
RGBA, to about 35 to 42 dB. The test of the drawn atlas at 40 dB or more over visible color through
a leaves manifest failed first at 32.46, Pillow decodes mode 7's blocks as the encoder means them,
and Modeling's six files keep their bytes, opaque throughout. The sample's albedo changes at its
hole's edge and is written again. Tools is pinned at `1e1ec63` by its pin script, no check new or
changed, and the devlog leaves out the old sentence of two words. The strict build is clean with 124
tests passing (`dotnet test Materials.Tests`).

The first of the next three in the commit carrying this line, the build's time read before anything
is ported. Under the profiler Modeling's build spent 65% in mode 1's partition search, which for
each of 64 partitions summed each subset's covariance from its colors, 19% in mode 6 and 10% in mode
1's full encoding. The search sums each color's moments once a block and a subset's covariance from
them, the second subset's as the block's less the first's, and Modeling's build goes from 94 s to 44
s (`time python3 -I -B scripts/textures.py Modeling/Textures/textures.json --out`), its six files
the same bytes as before (`cmp`), the sample's held by its test. After it mode 1 takes 52% of the
build, half the search and half the full encoding, and mode 6 36%, so no one cost stands far over
the rest and nothing more is mended here. Tools is pinned at `dc117ac`, and the cheatsheet written
again changes six lines, the tuples of `PictureOf`, `Decode`, `SplitSum`, `SplitSumIntegrated`,
`HitShares` and `LevelSize` with their members' names. The strict build is clean with 123 tests
passing (`dotnet test Materials.Tests`).

The third of the three in the commit carrying this line, the encoder by content and BC7's mode 1.
Measured first, mode 6 holds a two-color edge at 49.38 dB, its two colors on one line, and loses
where a block's colors leave one line, three flat colors a block at 16.04 dB, two gradients a block
at 24.12 and lettering on a varied ground at 30.96. An opaque block whose mode 6 error passes a mean
of 4 a channel is tried in mode 1's two subsets, of the two partitions whose colors lie nearest the
lines through them, and kept there where mode 1 holds it closer, which takes those three to 54.15,
44.49 and 37.78 dB and leaves the edge and a gradient as they were. Modeling's carpet goes from
45.27 to 46.40 dB and its wallpaper from 46.16 to 49.44, 12.8% and 9.8% of their blocks in mode 1,
at 0.93 and 0.51 ms a block where mode 6 alone took 0.12, so Modeling's build takes 94 s. `psnr_bc7`
decodes each block in its own mode, and Pillow decodes mode 1's blocks as the encoder means them.
The test of three colors and of two gradients a block at 40 dB or more failed first at 14.79, and
the reading `2026-11-18-item-3-bc7-modes.webp` shows the content kinds before and after. Modeling's
two albedos change and its normals and surfaces keep their bytes, and Vegetation's albedos change
where an opaque block is tried, its normals, surfaces and depths the same, the surfaces' alpha being
their translucency. The strict build is clean with 123 tests passing (`dotnet test
Materials.Tests`).

The second of the three in the commit carrying this line, `MaterialFile`, a material as a JSON file
of its own beside its pictures, `format` `material/1`, every factor under its name in camel case, a
field left out at its default, a layout by a name of `PictureLayout`'s or four roles, and the
pictures' paths relative to the file's folder, joined on reading and climbing by `..` on writing. A
field the format does not have, a word it does not know, a broken layout and a broken rule are
refused with the reason. `MaterialDescription` compares by its factors and its pictures in order, so
a description written and read again is the same one. The tests were written after the type, where
the order asks them first, and two trials show they fail, the path joining taken out and the
equality made to skip the pictures failing three of them. The strict build is clean with 122 tests
passing (`dotnet test Materials.Tests`).

The first of the next three in the commit carrying this line, a picture of a format the module does
not read. `IMaterialFiles.Decode(path, file)` is a method with a default that decodes nothing, so no
binder breaks, and `MaterialMeans` asks it for any file `Ktx2` refuses, a supercompressed KTX2 among
them, naming the path where the engine decodes none of it either. The README says what `Decode`
owes, four bytes a texel, rows from the top, straight alpha and each channel as the file stores it,
sRGB or linear by the picture's role, and a test holds the rows and the numbers, a surface decoded
by the engine under a KTX2 albedo whose top row alone is opaque keeping that row's roughness of one.
The three tests failed first, the KTX2 reader refusing both pictures and the refusal naming no path.
The strict build is clean with 110 tests passing (`dotnet test Materials.Tests`).

The fit's sheet in the commit carrying this line, `2026-11-18-item-3-split-sum-fit.webp`, Karis's
fit against the split sum integrated, the share reflected by roughness and cosine for a dielectric
of f0 0.04 and a white metal of f0 1, with the signed difference. Rays arriving at random meet a
surface at a cosine whose density is twice itself, which no engine is needed to say, and over such
hits the dielectric's difference has a mean of 0.0067, 15.8% of the hits past 0.01 and the largest
0.084 at a roughness and a cosine of 0.12, and the metal's a mean of 0.10, 95.6% past 0.01 and the
largest 0.509 at a roughness of 0.99 seen at a cosine of 0.008. Where a probe's hits fall in
roughness is the scene's materials', which only an engine's scene gives. The integral at a roughness
of one seen head on is worked by hand as 0.3069, which a test holds the integration to and where the
fit gives 0.45. The choice between the forms stays open until the radiance cascades and both engines
have read the sheet. The strict build is clean with 107 tests passing (`dotnet test
Materials.Tests`).

The emitted light's unit in the commit carrying this line, the answer to Modeling's import.
`MaterialDescription.EmissiveUnit` names what `Emissive` is measured in, `EmissiveUnit.Luminance`,
candelas a square meter and the default, or `EmissiveUnit.Unitless`, glTF's emissive factor times
its strength as they stand, since glTF gives the product no unit and no one luminance for a strength
of one serves every exposure. An importer writes the product with `Unitless`, and an engine takes a
luminance as it is and scales a unitless emission by a convention of its own. The test that a glTF
emission is kept with its unit named failed first at the build, the member being absent, and the
README's conventions say it. The strict build is clean with 106 tests passing (`dotnet test
Materials.Tests`).

The one tone in the commit carrying this line. The floor, the wall and the ceiling are one color,
sRGB 0.90, 0.90 and 0.89, the tone two of them held, the five other colors and the grid as they
were, the test that the three give one color and one picture failing first on the ceiling's 0.95.
The ceiling's stored hash is the floor's, the reading `2026-11-18-item-3-prototype-tables.webp` is
made again, and the cheatsheet and the devlog are written again. Tools is pinned at `75d77f2` with
its seven facts in their form, `No_Tracked_Text_Names_An_Engine` and
`The_Readme_Opens_With_Its_Link_Row` passing on their first run, and the cheatsheet is one word
throughout. The strict build is clean with 105 tests passing (`dotnet test Materials.Tests`).

The sweep in the commit carrying this line, the module naming no engine and describing no engine's
form or table, the package and assembly name apart. The reviewer's `git grep` found 9 lines before
and finds none after, the README's opening and binding section, AGENTS.md's opening, the prototype
reading's caption, the devlog drawn from it and a test's comment, and the comments of the workflow,
`Directory.Build.props` and the library's project that spoke of the engines are reworded. The
prototype reading shows the one table alone. `SurfaceResponse`'s floors are named for what they are,
`LeastRoughnessFullPrecision` at 0.045 and `LeastRoughnessHalfPrecision` at 0.089, Filament's two,
and the README says what each `HitForm` is for. `scripts/textures.py` writes a set's mean color as
the mean of its opaque texels in linear light written in sRGB, as Vegetation's `cb2ab62` does, its
test failing first at 0.5 where 0.7354 belongs for a tile half white and half black. The strict
build is clean with 102 tests passing (`dotnet test Materials.Tests`).

Decision line to carry: the prototype table is `Prototypes`, BevyCSharp's colors and grid tones,
chosen by the owner on 2026-11-18 from `2026-11-18-item-3-prototype-tables.webp`. BevyCSharp's
bridge takes it by reading the table, the grid and the pictures from the module, its look and its
level editor's pictures unchanged, which the module's hashes hold. 3DEngine takes it by replacing
its own table, the floor, wall and ceiling grays of 79, 181 and 209, and its grid's tones of 230, 89
and 173 with the module's, its stairs, door, window and hazard keeping their colors and lightening
by the grid's face.

Part 5 in the commit carrying this line, `SurfaceResponse`, both forms written down as they stand
and no choice made, Decision 6's room choosing. It holds GGX's distribution, Smith's height-
correlated visibility, Schlick's Fresnel, Lambert's and Burley's diffuse, `F0` from the material's
reflectance, the general form, Karis's fit of the split sum and the split sum integrated by
importance sampling, each in radiometric form, and `HitShares` by `HitForm.Lobe`, a reflectance of
0.04 for every dielectric with the share held to one, and `HitForm.SplitSum`, the material's
reflectance with one less the share held to zero, with the floors of roughness of the two lit
passes, 0.045 and 0.089. The two forms give the same shares at a reflectance of 0.04, 0.015696 for a
rough gray head on, and part at 0.0144, a perceptual 0.3, where `SplitSum` gives 0.004115. Karis's
fit stands within 0.396 of the integrated split sum over a grid of 16 by 16, the largest at a
roughness of 0.97 and a cosine of 0.03, a grazing view of a rough surface, which both forms read at
a probe's hit; the integration returns a mirror's light whole head on and never more than it is
given, 1.00005 at most. The strict build is clean with 100 tests passing (`dotnet test
Materials.Tests`).

Part 4 in the commit carrying this line, `Prototypes`, one table of the seven parts' colors, the
grid of a meter's cell, a prototype's picture tinted in linear light and a prototype as a
`MaterialDescription`, rough at 0.85 and not metal. The table and the grid's tones proposed are
BevyCSharp's, whose remarks give their reason, and the seven pictures at 512 pixels are BevyCSharp's
level editor pictures byte for byte, held by their hashes. The reading `2026-11-18-item-3-prototype-
tables.webp` sets both engines' tables side by side for the owner, stairs, door, window and hazard
one color in both and darker in 3DEngine's for its grid face of 230 against 252, floor, wall and
ceiling its grays of 79, 181 and 209 against near whites of 0.90, 0.90 and 0.95. No table is final
until the owner has seen it, and neither engine changes its prototypes before. The strict build is
clean with 94 tests passing (`dotnet test Materials.Tests`).

Part 3 in the commit carrying this line. `MaterialDescription` holds glTF's factors with the
reflectance at normal incidence, 0.04 where nothing is given, the emitted light in candelas a square
meter and its pictures, and says every rule it breaks, a factor out of its range or a role two
pictures hold. `Reflectance` gives glTF's index of refraction and the perceptual reflectance of
`0.16 r^2` as functions of it, 1.5 and 0.5 both 0.04. `MaterialMeans.Of` reads a material's pictures
through `IMaterialFiles`, the one interface the module declares, from the first level of 64 texels a
side or fewer, the color in linear light and every mean weighted by the opacity as the alpha mode
reads it, which settles the mean color the two scripts wrote as a mean of encoded numbers. The
README names the interface and the conventions of color and light, and its binding block, run by the
host, takes a material's means through it. The strict build is clean with 86 tests passing (`dotnet
test Materials.Tests`).

The BC7 encoder's mend in the commit carrying this line. Its power iteration starts from the
covariance's column of the channel that varies most, where it started at (1, 1, 1, 1), which a block
whose red and blue move against each other turned to nothing, so the block encoded as its mean. The
sample's albedo goes from 23.70 dB to 34.30 dB and its mean error from the rings it is drawn from
from 13.71 of 255 to 1.64, the test holding it under 2 having failed at 13.71 first, and the reading
`2026-11-18-item-3-bc7-axis.webp` shows it whole and a block of it before and after. Modeling's
carpet holds at 45.27 dB and its wallpaper goes from 46.15 to 46.16, measured on the albedos built
from Modeling's sources with `--out`. Both collections are built again through `scripts/textures.py`
when their copies give way. Modeling's two albedos change, 622 bytes of the carpet's and 3,306 of
the wallpaper's, and its normals and surfaces are the same bytes. Every albedo and every surface of
Vegetation's 43 files changes, both being BC7, by this start and by the opaque blocks' shared bits,
and its normals in BC5 and depths in BC4 are the same bytes, those encoders being untouched. The
width test reads the project files, the workflow, `build`'s and `scripts`' files and the Python
scripts' comments as the Levels module's does, and failed first on `scripts/textures.py:500` and
`:881`, both rewrapped. The bleeding of a surface by its translucency stands in the README's known
limits.

Part 2 in the commit carrying this line, `scripts/textures.py`, one encoder of Modeling's and
Vegetation's, Vegetation's recipe of parts with Modeling's tiles, its opaque blocks' shared bits and
its levels kept as they are. Built from Modeling's sources with `--out`, it writes Modeling's six
files byte for byte (`cmp` against `Modeling/Textures`), and its sample is Vegetation's but for the
226 opaque blocks of the albedo's top level, each of which decodes to 255 where Vegetation's gave
254, the 30 blocks with transparency and the normal, surface and depth the same. The tests read the
sample through `Ktx2` and hold the script to its bytes where Python 3 and Pillow are found, skipped
with the reason elsewhere, and the opaque test failed on Vegetation's sample with 3,616 texels at
254, as the plain test did on a zstd copy of the normal. The merge found two faults the two scripts
share. The BC7 encoder starts its power iteration at (1, 1, 1, 1), which a block whose red and blue
move against each other turns to nothing, so the sample's ringed albedo encodes as flat blocks at
23.7 dB in all three scripts; the commit after this one mends it with its failing test, changing
both collections' bytes. A surface is bled by its own alpha, its translucency, where its kind is not
cut out, so a tile or a bark whose translucency is nothing in places would take its neighbors'
occlusion, roughness and metallic there; no set of either collection has such a surface, and it
stays open for a commit with its test. Vegetation's `TreeTextureSet.MeanColor` is documented as
linear sRGB, and both scripts write the mean of the encoded values, which part 3's `MaterialMeans`
settles.

The fresh read of `6f93fe6`, its seven findings mended in the commit carrying this line and none
refused. A level count is compared with what the picture's size holds, the base-two logarithm of its
longer side and one, before it is cast, so 2^31 levels and a fourth level of a 4 by 4 picture are
refused as data. `Texels.ByteCount` counts in 64 bits, and `Texels.Decode` refuses a picture whose
texels pass `Array.MaxLength`, as 32768 by 16384 does. The glTF layout test reads the channels as
numbers, which a swap of roughness and metallic in both layouts fails. The fixture counts mode 4's
rotations with its index selection and mode 5's rotations through, and holds pictures of 7 by 3, 5
by 6 and 6 by 5, 412 blocks in all. The remark on rounding says BC1's and BC4's are rounded down as
Pillow's are, where the Khronos Data Format Specification gives exact thirds, fifths and sevenths,
so a GPU's may differ by one. Each fault had its failing test first, and the strict build is clean
with 77 tests passing (`dotnet test Materials.Tests`).

Item 3's first Reply, read against the trees at Modeling's `163b218`, Vegetation's `f6579d6`,
Levels' `67b5dca`, RadianceCascades' `8d11f8c`, 3DEngine's `ee7ac712` and BevyCSharp's `8e7fa0f5`,
with the `bevy_pbr` 0.20 BevyCSharp draws with. The module has no public member yet, so no shape of
its own fits only the two engines; the README's opening names both, which the binding direction's
first commit turns into two examples.

**The texture encoders.** Modeling's `build/textures.py` is Vegetation's carried over, as its
docstring says, and the two share the encoding whole, BC7's mode 6 fitted along each block's
principal axis and again by least squares, BC5 as two BC4 blocks, box-filtered levels, the KTX2
header and its data format descriptor, and a recipe's `flip_green` for a source whose normal's Y
points down. They part in five places.

- Vegetation compresses each level with zstd at level 19 (scheme 2), which needs Python 3.14, and
  Modeling keeps the levels as they are, each at a multiple of sixteen bytes, since .NET's library
  holds no zstd. 3DEngine's KTX2 reader refuses a supercompressed level
  (`Ktx2TextureDecoder.cs:31`), so it reads Modeling's sets and none of Vegetation's. Vegetation's
  43 files hold 4.7 MiB stored against 6.6 MiB uncompressed, read from their level indexes, and
  Modeling's 6 hold 3.0 MiB.
- Modeling's `bc7_block` keeps the shared bit set in a block opaque throughout, so its alpha decodes
  to 255. Vegetation's takes the bit the color chooses, so an opaque block can decode to 254. The
  mend is Modeling's, and Vegetation's sets carry the fault, the top levels of its four barks
  holding 179 to 376 blocks whose alpha is 254 throughout, 1.8 to 2.3 percent of their blocks, read
  from the mode 6 blocks' alpha endpoints and shared bits.
- Vegetation alone writes BC4, a bark's depth for parallax occlusion, worked out from the normal
  map's slopes through a Fourier transform where the source has no height.
- Vegetation's levels keep a cut-out's leaves, the color and the surface weighted by the leaves'
  cover, the bare texels bled from the nearest leaf and the opacity scaled to keep each leaf box's
  share past one half. Modeling's levels are a plain box filter, and its recipes make tiles, a map
  resized with its edges wrapped and a scan averaged over its repeat.
- Vegetation embeds its collection and gives a set as `TreeTextureSet`, with its mean color and mean
  surface. Modeling's library carries neither, and its tests decode BC7 and BC5 in C#
  (`TexturesTests.cs:120,152`).

A third encoder stands in BevyCSharp's `build/make-scene-pack.py` (BC1, BC4, BC5, BC7's mode 6 and
KTX2 with zstd), whose packs 3DEngine's script of the same name takes with the zstd removed, and
both engines decode BC for a texture's mean, 3DEngine on the GPU and BevyCSharp in Rust
(`field_means.rs`).

**A level's prototypes.** Levels finds a material's picture by its name (`LevelPictures.Find`),
`proto/floor` as the `floor` prototype at 512 texels a side and any other as a PNG or JPEG under
`textures/`, and says its size through `ILevelMaterials.PictureSize`, its one interface. Modeling's
`SlotLook` draws a slot given nothing as the prototype of its name and holds no color, since the
engine holds the prototypes. The colors and the grid stand in each engine, 3DEngine's
`E3D.Prototypes.cs:23-33` and BevyCSharp's `Modeling.Prototypes.cs:20-29`, rough at 0.85 and not
metal in both. Stairs, door, window and hazard agree to the byte. Floor, wall and ceiling do not,
3DEngine's grays of 79, 181 and 209 against BevyCSharp's sRGB 0.90, 0.90 and 0.95, which its remarks
keep near white since a gray reads dull under the sky. The grid is one design at 1024 pixels a meter
in both, a meter's line a 128th of the cell with the half's, the quarters' and the `1m` mark, each
in tones of its own, 3DEngine's face, line and fine 230, 89 and 173 against BevyCSharp's 0.99, 0.6
and 0.82. BevyCSharp alone writes the pictures a level editor shows, tinted in linear light
(`LevelSpawner.cs:175`), and 3DEngine takes no level yet.

**What each engine draws a surface with.** 3DEngine describes a material in four types,
`ModelMaterial` in sRGB bytes, the ECS `Material` in linear numbers, and `MaterialDescription` and
`SceneMaterialPayload`, which no renderer reads. Its model pass carries the factors in 96 bytes an
instance (`ModelNode.cs:58-98`) and binds five maps, the base color and the emissive through an sRGB
view and the normal, the metallic-roughness (G and B) and the occlusion (R) linear, the view chosen
by the slot and the asset's color space never read (`MeshEntityDraws.Looks.cs:119-136`). It shades
by GGX with Smith's height-correlated visibility and Schlick's Fresnel, an `f0` of 0.04 mixed toward
the albedo by metallic, Lambert's diffuse weighted by one minus the Fresnel, roughness held at 0.045
or more and a split-sum table of its own, 32 by 32 (`lights.slang:356-375`,
`modelpass.slang:576-586`). BevyCSharp hands `MaterialSettings` across its bridge as Bevy's
`StandardMaterial` (`assets.rs:117-273`), so its lit pass is Bevy's shader and none of its own. That
is GGX with the same visibility and Fresnel, an `f0` of 0.16 times the reflectance squared, 0.04 at
the default of 0.5, Burley's diffuse, a term for multiple scattering, roughness held at 0.089 or
more and Bevy's DFG table. It binds a set's surface picture as the occlusion, the metallic-roughness
and the diffuse transmission at once, with factors of one (`Trees.Materials.cs:53-63`), and takes a
picture's color space from the caller, since Bevy's KTX2 loader ignores the file's. 3DEngine's flat
path writes a glTF's linear base color factor into its sRGB bytes unencoded (`E3D.Models.cs:198`),
which `ModelNode.cs:85` decodes as sRGB, so a factor of 0.5 draws at 0.21, where the ECS path
encodes first; that fault is the engine's.

**The two surface responses at a probe's hit.** Both read a cell's paint and gloss, and both take
the light from all around by Karis's fit of the split sum, with the same constants in
`probelight.slang:479-485` and `bcs_gi.slang:667-672`. They part in two places. 3DEngine's `f0` is
0.04 for every dielectric (`probelight.slang:504`), and BevyCSharp's is 0.16 times the cell's
reflectance squared (`bcs_gi.slang:760`), the same at the default and 0.0144 at the 0.3 a tree's far
card sets (`Trees.CardPictures.cs:207`). 3DEngine reflects a lamp at a hit by the GGX lobe
(`gi.slang:394-408`), and BevyCSharp by the split sum's share, the diffuse and the glossy together
times the light (`bcs_gi.slang:765`). The field keeps a paint and a gloss a cell, a byte a channel,
3DEngine's gloss the roughness and the metallic with the light let through in the paint's alpha, and
BevyCSharp's the roughness, the metallic, the reflectance and the transmission.

**What the module holds.** Plain values and arrays, named in glTF 2.0's metallic-roughness terms and
its extensions' where it goes past them, since every engine reads glTF, so an engine of another
shading model reads a description by the quantities it names rather than by a response.

- `MaterialDescription`, a record of the base color in linear RGBA, metallic, roughness as glTF's
  perceptual one, the dielectric's reflectance at normal incidence (0.04 by default, of which glTF's
  ior of 1.5 and Bevy's remapped 0.5 are each one function), the emissive color in linear numbers
  with its luminance in candelas a square meter, the normal's scale, the occlusion's strength, the
  diffuse transmission (`KHR_materials_diffuse_transmission`), glTF's three alpha modes with the
  mask's cutoff, whether it is double-sided, and its pictures.
- `MaterialPicture`, a picture's path, its format and the roles it is bound in, a channel each, so
  one surface picture is the occlusion in R, the roughness in G, the metallic in B and the diffuse
  transmission in A. A role fixes its color space, sRGB for the base color and the emissive and
  linear for the rest, so no engine chooses it at each call. The normal is tangent-space with its Y
  up the picture as glTF's, two channels in BC5 with Z rebuilt, and the depth is one channel, white
  the deepest.
- `Ktx2` and the block decoders, a file's format, size, color space and levels read from its bytes,
  and BC7, BC5, BC4 and BC1 decoded to RGBA bytes, levels kept as they are read and supercompressed
  ones refused with the reason.
- `MaterialMeans`, a material's mean color over its opaque texels and its mean surface, which a
  field paints a cell with and a far card draws with, worked out once where 3DEngine, BevyCSharp and
  Vegetation each work them out today.
- `Prototypes`, the seven names and their colors, rough at 0.85, the grid's pixels at a size and a
  prototype's picture tinted in linear light, with one table of colors, which asks the review's word
  between the two. BevyCSharp's is proposed, whose remarks give its reason, and it turns 3DEngine's
  floor, wall and ceiling near white.
- `SurfaceResponse`, the response as C# functions, GGX's distribution, Smith's height-correlated
  visibility, Schlick's Fresnel, Lambert's and Burley's diffuse, Karis's fit, the split-sum table
  and both hits' forms behind a choice each engine sets, tested against values worked by hand. It
  has no Slang, since BevyCSharp's lit pass is Bevy's and the hits' kernels move into
  RadianceCascades, which holds its own form until Decision 6's room chooses, and a Slang file comes
  when a kernel there asks for one.
- `scripts/textures.py`, one encoder of the two, with Modeling's opaque bit and tiles and
  Vegetation's BC4, depth and cut-out levels, run on a module's manifest by its path as Tools'
  scripts are, writing levels as they are by default, which both engines and .NET read, and zstd
  where a manifest asks for it.

**What it leaves.** The texture sets, their manifests and their sources stay with the module whose
work they serve (Modeling's Decision 8), Levels keeps its file's conventions (`proto/`, `textures/`
and the 512 texels), each engine keeps its own material type and the flags only it draws by
(3DEngine's shadows, `BouncesLight` and subsurface, BevyCSharp's clearcoat, anisotropy, specular
transmission and texture transform), and the scene packs' encoders stay the engines' until the
review asks for them.

**The interface.** The module declares one, `IMaterialFiles`, a picture's bytes by its path, which
`MaterialMeans` reads through, and an engine binds the rest by mapping a description to its own
material. No module takes another (Decision 3), so Modeling and Vegetation run the script by its
path in a checkout of this repository on the machine that imports, and their tests keep their own
readers, and Vegetation's `TreeTextureSet` stays its own, a species' files, which an engine maps to
a description. Whether a module may take this one as a submodule, so Modeling's tests and
Vegetation's means read through `Ktx2`, is the review's to say.

**The order.** One commit a part, each with its tests.

1. `MaterialPicture`'s roles, channels and color spaces, and `Ktx2` with the decoders, tested on
    files built in the test.
2. `scripts/textures.py` with a sample set it writes under `Materials.Tests/references`, read back
    through `Ktx2` against the means it records, its bytes held where Python 3 and Pillow are found
    and the test skipped with the reason elsewhere (N 3.2).
3. `MaterialDescription` with the reflectance's conversions, and `MaterialMeans` through
    `IMaterialFiles`.
4. `Prototypes`.
5. `SurfaceResponse`.

The binding direction's four commits follow this Reply's, the README's section and the host growing
with each part that declares an interface. Item 4 comes after part 2 for the script, Vegetation's
collection imported again with its bytes changed by the opaque bit and its levels kept as they are,
and each module's copy deleted by its session.
