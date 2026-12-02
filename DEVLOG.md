# Materials devlog

What landed in Materials, by day and newest first, with the pictures taken on the way, the captures
the repository keeps under `.github/assets` and the pictures made while an item was built, kept
under `.github/assets/readings` as WebP files named by their day, each on the day its name says, and
the notes written beside them as Markdown files named the same way. A line under Done names the item
of .github/REVIEW.md or .github/REVIEW-ARCHIVE.md and the commit that closed it.

## 2026-12-02

![](.github/assets/readings/2026-12-02-item-6-spheres.webp)
Two rows of seven spheres in each half, a dielectric in red and a metal in gold, roughness 0.08 on
the left to 1 on the right, lit by one light and a sky, drawn with the same view and exposure, as
the response drew them before with a single bounce in the upper half and with the lobe's energy
given back in the lower, the highlight and the light from all around both multiplied by
SurfaceResponse.EnergyCompensation and the light from all around read from the integrated split sum.
Under the columns stand the share a white lobe loses head on, 0% at a roughness of 0.08, 11.6% at
0.54, 50.9% at 0.85 and 69.3% at 1, and the factor the compensation gives it, 1.00, 1.13, 2.04 and
3.25. The red dielectric barely moves, its reflectance 0.04, and the gold grows brighter and warmer
as it grows rough, by 1.8 on a scale of 255 at a roughness of 0.08 and 28.5 at one, taken over the
whole picture of the sphere.

![](.github/assets/readings/2026-12-02-item-7-spheres.webp)
A sphere in each of three rows and three columns, a navy and cream checker with flat normals above,
a red with a map of bumps in the middle and the checker with the bumps below, drawn at a distance
where a pixel covers about 3.7 texels, the supersampled render on the left, the levels the box on
the stored bytes made in the middle and the levels made of what the texels mean on the right, the
difference to the supersampled one in linear light under each, 0.0957 to 0.0086, 0.0310 to 0.0241
and 0.0901 to 0.0314.

![](.github/assets/readings/2026-12-02-item-8-clearcoat.webp)
A red dielectric of roughness 0.6 above and a gold metal of roughness 0.8 below, each bare on the
left and under a clear coat of one to the right, the coat's roughness 0.03, 0.1, 0.2, 0.35, 0.55 and
0.8, lit by one light and a sky, so the coat's highlight is small and sharp over the dull base and
widens and fades as the coat roughens until it is lost in the base's own.

![](.github/assets/readings/2026-12-02-item-8-sheen.webp)
A dark blue dielectric above and a dark red one below, both of roughness 0.7, each bare on the left
and under a sheen to the right, pale over the blue and amber over the red, the sheen's roughness
0.1, 0.25, 0.4, 0.6, 0.8 and 1, lit by one light and a sky, so the sheen is a thin bright rim toward
the light at a low roughness, which widens and softens over the whole sphere as the roughness rises
and takes the base's color toward its own.

![](.github/assets/readings/2026-12-02-item-8-anisotropy.webp)
A gold metal of roughness 0.35 in two rows of seven, its anisotropy 0 on the left to 1 on the right,
the tangent running round the sphere's vertical axis above and turned a quarter below, the highlight
a round spot at none that stretches into a band along the brushing as the strength rises, and across
it in the second row.

![](.github/assets/readings/2026-12-02-item-8-specular.webp)
A teal dielectric of roughness 0.3 in two rows of seven, the specular strength 0, 0.25, 0.5, 1, 1.5,
2 and 3 above with a white color, so the highlight is absent at none and grows with the strength,
and the specular color white, red, amber, green, sky, blue and gray below at a strength of one, so
the highlight takes each color's tint.

![](.github/assets/readings/2026-12-02-item-8-volume.webp)
An amber medium above and a teal one below in spheres of one meter, unrefracted over a light
backdrop, the attenuation distance 8, 4, 2, 1, 0.5, 0.25 and 0.125 meters from left to right, so a
sphere is a pale tint of its color at a long distance and deepens toward the color and then darker
as the distance shortens, the center, where the chord is longest, always the deepest and the rim,
where it is zero, passing the backdrop's light.

![](.github/assets/readings/2026-12-02-item-9-bc7-modes.webp)
The reference picture of sixteen blocks on a white ground, its source, its decode from the writer's
BC7 with each block outlined and labeled with its mode and the error of each texel in gray, 48 times
over, so mode 1 holds the three-color blocks, mode 6 the gradients and the empty ground and mode 7
the cut edge, with the figure of the blocks of each mode against the source, 54.15, 55.40 and 41.60
dB, and of the whole picture, 47.05 dB.

![](.github/assets/readings/2026-12-02-item-9-bc1.webp)
The reference picture of sixteen blocks on a white ground, its source, its decode from the writer's
BC1 with each block outlined and labeled with its figure and the error of each texel in gray, 48
times over, so the three-color blocks fall to 14.72 dB where four colors on one line cannot hold
them, the gradients keep 41.68 to 45.12 dB, the cut edge 27.45 to 29.45 dB and a flat block 49.89
dB, and the whole picture reads 20.55 dB in 128 bytes against BC7's 46.55 dB in 256.

![](.github/assets/readings/2026-12-02-item-9-bc3.webp)
A ramp whose alpha runs through every level on a white ground, its source, its decode from the
writer's BC3, its decode from BC1 and the alpha error of each texel in gray, 48 times over, so BC3
keeps the alpha to 40.93 dB where BC1 leaves it at 255, its color at 27.78 dB as BC1 holds it, in
256 bytes, the size of BC7, which reads 34.72 dB in color and 45.47 dB in alpha.

![](.github/assets/readings/2026-12-02-item-9-bc6h-decoder.webp)
The fourteen modes of BC6H on a white ground, each as the module decodes it, as Pillow decodes it
and as the difference of each texel in gray, 48 times over, so 6140 of 6144 texels read equal and 4
differ by one level, 3 in mode 3 and 1 in mode 4, and the signed format, which Pillow misreads for
negatives, is held to a port of bcdec by the tests.

![](.github/assets/readings/2026-12-02-item-9-bc6h-encoder.webp)
A picture of a sun over a dark ground on a white ground, its source, its decode from the writer's
BC6H and the error of each texel in gray, 8 times over, so the top reads 27.19 dB with a block of a
negative, a NaN, an infinity and 60000 in its corner and 42.47 dB without it, the levels below read
27.01, 22.18, 38.44 dB and a single texel 94.04 dB, in 688 bytes of blocks against the 3168 bytes of
the top as halves.

![](.github/assets/readings/2026-12-02-item-10-published-metals.webp)
Eight metals lit by the F0 Filament publishes, gold and copper and brass warm, silver and aluminum
near neutral, and six spheres of one F0 whose roughness is the GGX alpha fitted to the Ngan metals,
so aluminium, brass, chrome, chrome-steel and steel hold a highlight of about 0.08 in roughness and
nickel, at a slope of 0.0424, a wider one at 0.200.

## 2026-11-22

![](.github/assets/readings/2026-11-22-item-4-spheres.webp)
Fourteen spheres lit by one light and a sky, drawn on the CPU by the response in the library, a
dielectric in red above and a metal in gold below, their roughness from 0.08 on the left to 1 on the
right, so the highlight is seen to widen and fade.

## 2026-11-18

![](.github/assets/readings/2026-11-18-item-3-bc7-axis.webp)
The sample's ringed albedo as drawn, on the left, as the BC7 encoder wrote it with its power
iteration started at (1, 1, 1, 1), in the middle, each block flat at its mean and 23.70 dB over the
picture, and as it writes it started from the column of the channel that varies most, on the right,
34.30 dB, the whole picture above and its top-left block below, where Modeling's carpet holds at
45.27 dB and its wallpaper goes from 46.15 to 46.16.

![](.github/assets/readings/2026-11-18-item-3-prototype-tables.webp)
The seven prototypes of the module's one table, a meter's cell of the grid at 256 pixels tinted in
linear light, floor, wall and ceiling one near white at sRGB 0.90, stairs orange, door green, window
blue and hazard red, over a grid whose face is 0.99, its lines 0.6 and its quarters' lines 0.82.

![](.github/assets/readings/2026-11-18-item-3-split-sum-fit.webp)
Karis's fit of the split sum against the split sum integrated by importance sampling, the share of
the light from all around a surface reflects toward the eye, roughness 0 to 1 across and the cosine
to the eye from 1 at the top to 0 at the bottom, a dielectric of f0 0.04 above and a white metal of
f0 1 below, the difference red where the fit is higher and blue where it is lower, full at 0.049
above and 0.415 below. The dielectric's largest difference is 0.084, at a roughness and a cosine of
0.12, and over the hits of rays arriving at random, whose cosine has a density of twice itself, its
mean is 0.0067 with 15.8% of the hits past 0.01. The metal's largest is 0.509, at a roughness of
0.99 seen at a cosine of 0.008, its mean over the hits 0.10 with 95.6% past 0.01, the fit holding
0.45 at a roughness of one where the integral worked by hand gives 0.3069 head on.

![](.github/assets/readings/2026-11-18-item-3-bc7-modes.webp)
The BC7 encoder by content, each picture 64 by 64 texels at four pixels a texel, its source on the
left, mode 6 alone in the middle and modes 6 and 1 on the right, mode 1 tried for an opaque block
whose mode 6 error passes a mean of 4 a channel, 42 dB; a two-color edge holds at 49.38 dB both
ways, three flat colors a block go from 16.04 to 54.15 dB, two gradients a block from 24.12 to
44.49, lettering on a varied ground from 30.96 to 37.78 and a corner of Modeling's scanned wallpaper
from 46.39 to 50.06, at about 3 ms a block tried against 0.12 for mode 6 alone, Modeling's carpet
taking 0.93 ms a block for 46.40 dB where it took 0.12 for 45.27.
