# Materials cheatsheet

Every public type of `3DEngine.Materials` with its members, a line each of its declaration and the
first sentence of its summary. A material is a `MaterialDescription` of glTF's factors and its
`MaterialPicture`s, each picture a `PictureLayout` of `PictureRole`s whose file `Ktx2` reads and
`Texels` decodes, its means taken by `MaterialMeans` through the engine's `IMaterialFiles`, a lit
surface's response written down in `SurfaceResponse`, and a level blocked out in `Prototypes`. The
README's section Binding it in your engine gives the conventions and the smallest binding.

<!-- written by Cheatsheet.Write from the built library -->
```csharp
enum PictureRole                                         // What a channel of a material's picture holds, in glTF 2.0's terms and its extensions'
BaseColor = 0,                                           // The base color, the albedo of a dielectric and the reflectance of a metal, sRGB
Opacity = 1,                                             // How opaque the surface is, one for opaque, as glTF's base color alpha
NormalX = 2,                                             // The tangent-space normal's X, toward the texture's U, from zero for -1 to one for +1
NormalY = 3,                                             // The tangent-space normal's Y, up the picture as glTF's and OpenGL's normal maps have it, from zero for -1 to one for +1
NormalZ = 4,                                             // The tangent-space normal's Z, toward the viewer from the surface, or nothing where a picture holds X and Y alone and Z is rebuilt to make a unit length
Occlusion = 5,                                           // How much of the light from all around reaches the surface, one for all of it
Roughness = 6,                                           // The perceptual roughness glTF names, its square the GGX distribution's alpha
Metallic = 7,                                            // How metal the surface is, one for a metal
DiffuseTransmission = 8,                                 // The share of light let through the surface and scattered, as glTF's KHR_materials_diffuse_transmission names it, a leaf's translucency
Emissive = 9,                                            // The light the surface emits, its color and strength, sRGB
Depth = 10,                                              // The depth below the surface for parallax occlusion, one for the deepest, a depth rather than a height
Clearcoat = 11,                                          // How much of a clear coat covers the surface, one for all of it, as glTF's KHR_materials_clearcoat names it, linear
ClearcoatRoughness = 12,                                 // The perceptual roughness of the clear coat, its square the coat's GGX alpha, linear
SheenColor = 13,                                         // The color of the sheen on the surface's fibers, as glTF's KHR_materials_sheen names it, sRGB
SheenRoughness = 14,                                     // The perceptual roughness of the sheen, its square the lobe's alpha, linear, which glTF keeps in the alpha of the sheen color's picture or in a picture of its own
AnisotropyX = 15,                                        // The anisotropy direction's X, along the tangent, from zero for -1 to one for +1, as glTF's KHR_materials_anisotropy keeps it in the red of its picture, linear
AnisotropyY = 16,                                        // The anisotropy direction's Y, along the bitangent, from zero for -1 to one for +1, linear
AnisotropyStrength = 17,                                 // How anisotropic the surface is, one for the most, which glTF keeps in the blue of the anisotropy picture, linear
SpecularStrength = 18,                                   // How strong the dielectric's specular reflection is, one for the full reflectance and zero for none, as glTF's KHR_materials_specular keeps it in the alpha of its picture, linear
SpecularColor = 19,                                      // The color the dielectric's reflectance at normal incidence is multiplied by, as glTF's KHR_materials_specular names it, sRGB
Thickness = 20,                                          // How thick the volume beneath the surface is, one for the full thickness, as glTF's KHR_materials_volume keeps it in the green of its picture, linear

record PictureLayout                                     // What each of a picture's four channels holds, red, green, blue and alpha, nothing where one holds nothing, and the color space it is read in
PictureLayout(PictureRole? r, PictureRole? g, PictureRole? b, PictureRole? a);  // A layout of the four channels' roles
PictureLayout Color { get; }                             // The base color in red, green and blue and the opacity in alpha, sRGB
PictureLayout Normal { get; }                            // The normal's X and Y in red and green, its Z rebuilt, as BC5 holds it
PictureLayout Surface { get; }                           // The occlusion in red, the roughness in green, the metallic in blue and the diffuse transmission in alpha, linear
PictureLayout MetallicRoughness { get; }                 // glTF's metallic-roughness texture, the roughness in green and the metallic in blue
PictureLayout Occlusion { get; }                         // glTF's occlusion texture, the occlusion in red
PictureLayout Emissive { get; }                          // The emitted light in red, green and blue, sRGB
PictureLayout Depth { get; }                             // The depth for parallax occlusion in red, as BC4 holds it
PictureRole? R { get; }                                  // What red holds, or nothing
PictureRole? G { get; }                                  // What green holds, or nothing
PictureRole? B { get; }                                  // What blue holds, or nothing
PictureRole? A { get; }                                  // What alpha holds, or nothing
ColorSpace ColorSpace { get; }                           // sRGB where red, green and blue hold a color, linear otherwise
int? ChannelOf(PictureRole role);                        // The channel a role stands in, 0 for red to 3 for alpha, the first of the three for a color, or nothing where the picture does not hold it
bool Holds(PictureRole role);                            // Whether the picture holds a role
ColorSpace ColorSpaceOf(PictureRole role);               // The color space a role is read in, sRGB for a color and linear for the rest

record MaterialPicture                                   // A picture a material is drawn with, where it is and what its channels hold
MaterialPicture(string Path, PictureLayout Layout);
string Path { get; init; }                               // The picture's path among the engine's files, as the material's description names it, read by the engine
PictureLayout Layout { get; init; }                      // What each channel holds, which also gives the color space it is read in
ColorSpace ColorSpace { get; }                           // The color space the picture is read in, its layout's

record MaterialDescription                               // What a surface is, in glTF 2.0's metallic-roughness terms and its extensions', each factor and the picture that scales it, so an engine of any shading model reads the quantities it names
MaterialDescription();
Vector4 BaseColor { get; init; }                         // The base color in linear numbers from zero to one, with the opacity in W
float Metallic { get; init; }                            // How metal the surface is, from zero to one
float Roughness { get; init; }                           // glTF's perceptual roughness from zero to one, whose square is GGX's alpha
float Reflectance { get; init; }                         // The share of light a dielectric reflects at normal incidence, from zero to below one, as Reflectance converts it, a metal taking its reflectance from its base color instead
Vector3 Emissive { get; init; }                          // The light the surface emits, linear RGB in the unit EmissiveUnit names, candelas a square meter where nothing else is said
EmissiveUnit EmissiveUnit { get; init; }                 // What Emissive is measured in, a luminance or glTF's unitless factor times its strength
float NormalScale { get; init; }                         // How far the normal map tilts the surface, glTF's scale, one as the map gives it
float OcclusionStrength { get; init; }                   // How much the occlusion map darkens the light from all around, from zero for none to one for all it says
float DiffuseTransmission { get; init; }                 // The share of light let through the surface and scattered, from zero to one, as glTF's KHR_materials_diffuse_transmission names it
float Clearcoat { get; init; }                           // How much of a clear coat covers the surface, from zero for none to one for all of it, as glTF's KHR_materials_clearcoat names it
float ClearcoatRoughness { get; init; }                  // The perceptual roughness of the clear coat, from zero to one, its square the coat's GGX alpha
Vector3 SheenColor { get; init; }                        // The color of the sheen on the surface's fibers in linear numbers from zero to one, black for none, as glTF's KHR_materials_sheen names it
float SheenRoughness { get; init; }                      // The perceptual roughness of the sheen, from zero to one, its square the lobe's alpha
float SpecularStrength { get; init; }                    // How strong the dielectric's specular reflection is, one for the full reflectance as Reflectance gives it and zero for none, as glTF's KHR_materials_specular names it
Vector3 SpecularColor { get; init; }                     // The color the dielectric's reflectance at normal incidence is multiplied by, white for none, in linear numbers
float AnisotropyStrength { get; init; }                  // How anisotropic the surface's highlight is, from zero for round to one for the most stretched, as glTF's KHR_materials_anisotropy names it
float AnisotropyRotation { get; init; }                  // The angle in radians, counter-clockwise from the tangent toward the bitangent, that the direction of the stretch is turned by, which the anisotropy picture's own direction is read with when there is one
float Thickness { get; init; }                           // How thick the volume beneath the surface is, in meters of the mesh's coordinate space, zero for a thin-walled surface, as glTF's KHR_materials_volume names it
float AttenuationDistance { get; init; }                 // The average distance light travels in the medium before it is absorbed, in meters of the world, as glTF's KHR_materials_volume names it, infinite for a medium that absorbs none
Vector3 AttenuationColor { get; init; }                  // The color white light turns into on reaching AttenuationDistance, in linear numbers from zero to one, white for none
AlphaMode AlphaMode { get; init; }                       // How the opacity is read
float AlphaCutoff { get; init; }                         // The opacity a texel reaches to be drawn under Mask
bool DoubleSided { get; init; }                          // Whether the surface is seen from behind as well as from the front
IReadOnlyList<MaterialPicture> Pictures { get; init; }   // The pictures that scale the factors, no role held by two of them
MaterialSound? Sound { get; init; }                      // How the surface treats sound, or nothing where the material says none
MaterialBody? Body { get; init; }                        // What a body of the material is, or nothing where the material says none
bool Equals(MaterialDescription? other);                 // Whether two descriptions hold the same factors, the same pictures in the same order and the same sound and body
int GetHashCode();                                       // A hash of the factors, the pictures, the sound and the body, alike for descriptions Equals holds the same
(MaterialPicture Picture, int Channel)? PictureOf(PictureRole role);  // The picture that holds a role and the channel the role stands in, or nothing where none does
IReadOnlyList<string> Problems();                        // Each rule the description breaks, a sentence each, or none

enum AlphaMode                                           // How a material's opacity is read, glTF's three modes
Opaque = 0,                                              // The surface is opaque whatever its opacity says
Mask = 1,                                                // A texel is drawn where its opacity reaches the cutoff and left out elsewhere
Blend = 2,                                               // The surface is blended over what lies behind it by its opacity

enum EmissiveUnit                                        // What a material's emitted light is measured in
Luminance = 0,                                           // Linear RGB in candelas a square meter
Unitless = 1,                                            // glTF's emissive factor times its KHR_materials_emissive_strength, linear RGB as they stand, with no unit

class Reflectance                                        // A dielectric's reflectance at normal incidence, the share of light it reflects when lit and seen head on, and the two other forms an engine may take it in
float Dielectric = 0.04f;                                // The reflectance of most dielectrics, 0.04, an index of refraction of 1.5
float FromIor(float ior);                                // The reflectance of a dielectric of an index of refraction, as glTF's KHR_materials_ior gives it
float ToIor(float reflectance);                          // The index of refraction of a dielectric of a reflectance
float FromPerceptual(float perceptual);                  // The reflectance of a perceptual reflectance, 0.16 times its square, so 0.5 is 0.04 and 1 is 0.16, a gemstone's
float ToPerceptual(float reflectance);                   // The perceptual reflectance of a reflectance, the square root of a sixth and a quarter of it

record MaterialSound                                     // How a surface treats sound, the share of energy a bounce takes by octave band, how many decibels a wall of it holds back, and how much of what bounces is scattered
MaterialSound(BandValues Absorption, BandValues ReductionIndex, float ReferenceThickness, float Scattering);
BandValues Absorption { get; init; }                     // The share of energy a bounce takes in each band, zero to one
BandValues ReductionIndex { get; init; }                 // The sound reduction index in decibels in each band, zero or more
float ReferenceThickness { get; init; }                  // The thickness in meters the reduction index was measured at, above zero
float Scattering { get; init; }                          // The share of sent-back energy that is scattered, zero to one
float? LossFactor { get; init; }                         // The loss factor of the material's own vibration, above zero, or null where no source gives one
IReadOnlyList<string> Problems();                        // Each rule the sound breaks, a sentence each, or none

record MaterialBody                                      // What a thing made of the surface is as a body, how heavy, how rough, how lively and how stiff
MaterialBody(float Density, float Friction, float Bounce, float Hardness);
float Density { get; init; }                             // The mass of a cubic meter in kilograms, above zero
float Friction { get; init; }                            // The coefficient of friction, zero or more
float Bounce { get; init; }                              // The share of speed kept on leaving the surface, zero to one
float Hardness { get; init; }                            // Young's modulus in pascals, above zero
IReadOnlyList<string> Problems();                        // Each rule the body breaks, a sentence each, or none

struct BandValues                                        // Eight numbers, one for each octave band from 63 to 8,000 Hz, as a sound's absorption or its reduction by a wall is given
int Count = 8;                                           // How many bands a value holds, eight
BandValues(ReadOnlySpan<float> values);                  // The numbers of a value, the eight bands in order
IReadOnlyList<float> Frequencies { get; }                // The center of each band in hertz, 63 up to 8,000
float this[int band] { get; }                            // The number of a band
BandValues Uniform(float value);                         // The same number in every band
float[] ToArray();                                       // The eight numbers as an array, in band order
bool Equals(BandValues other);                           // Whether two values hold the same eight numbers
bool Equals(object? obj);                                // Whether another object is a value holding the same eight numbers
int GetHashCode();                                       // A hash of the eight numbers, alike for values that are equal
bool operator ==(BandValues left, BandValues right);     // Whether two values hold the same eight numbers
bool operator !=(BandValues left, BandValues right);     // Whether two values differ in a number
string ToJson();                                         // The value's JSON form, an array of eight numbers
BandValues FromJson(string json);                        // Reads a value from its JSON form

class PublishedAbsorption                                // Absorption coefficients by octave band that a published table gives for a few common surfaces, each row naming its source and which bands the source gives
string Source = "https://sengpielaudio.com/calculator-RT60Coeff.htm";  // The page every row was read from
IReadOnlyList<AbsorptionRow> Rows { get; }               // The rows, each a surface by the label its source gives it
AbsorptionRow? Find(string name);                        // The row of a label, or nothing where the table has none

record AbsorptionRow                                     // A surface's absorption by octave band as a published table gives it
AbsorptionRow(string Name, string Source, IReadOnlyList<float?> Absorption);
string Name { get; init; }                               // The surface, by the label its source gives
string Source { get; init; }                             // Where the figures were read, a page's address
IReadOnlyList<float?> Absorption { get; init; }          // The share of energy a bounce takes in each of the eight bands from 63 to 8,000 Hz, null where the source gives none
bool IsGiven(int band);                                  // Whether the source gives a band
BandValues ToBandValues();                               // The row as a BandValues, which holds a number in every band, so a row that leaves a band not given is refused

class PublishedReduction                                 // Sound reduction indices by octave band that published measurements give for two walls, each row naming its source, the thickness it was measured at and which bands the source gives
IReadOnlyList<ReductionRow> Rows { get; }                // The rows, each a wall by the label its source gives it
ReductionRow? Find(string name);                         // The row of a label, or nothing where the table has none

record ReductionRow                                      // A wall's sound reduction index by octave band as a published measurement gives it
ReductionRow(string Name, string Source, float Thickness, IReadOnlyList<float?> ReductionIndex);
string Name { get; init; }                               // The wall, by the label its source gives it
string Source { get; init; }                             // Where the figures were read, a publication and the place in it
float Thickness { get; init; }                           // The thickness in meters the figures were measured at
IReadOnlyList<float?> ReductionIndex { get; init; }      // The decibels the wall holds back in each of the eight bands from 63 to 8,000 Hz, null where the source gives none
bool IsGiven(int band);                                  // Whether the source gives a band
BandValues ToBandValues();                               // The row as a BandValues, which holds a number in every band, so a row that leaves a band not given is refused

class PublishedLoss                                      // Loss factors that a published table gives for building materials and metals, each row naming its source and, where the sound rows hold the same material, which row that is
string Source = "https://www.vibrationdata.com/tutorials_alt/damping.pdf";  // The page every row was read from
IReadOnlyList<LossRow> Rows { get; }                     // The rows, each a material and a kind of wave as its source labels them
LossRow? Find(string name, string wave = "not stated");  // The row of a material and a kind of wave, or nothing where none is given
LossRow? ForSoundRow(string soundRow);                   // The row that stands for a sound row, or nothing where the table has none

record LossRow                                           // A material's loss factor as a published table gives it
LossRow(string Name, string Source, string Wave, float Low, float High, string? SoundRow);
string Name { get; init; }                               // The material, by the label its source gives it, in lower case
string Source { get; init; }                             // Where the figure was read, a page's address and the table in it
string Wave { get; init; }                               // The kind of wave the figure is of, "flexural" or "longitudinal", or "not stated" where the source does not say
float Low { get; init; }                                 // The least loss factor the source prints, above zero
float High { get; init; }                                // The greatest loss factor the source prints, the same as Low where it prints one figure
string? SoundRow { get; init; }                          // The label of the sound row this material is, or null where no row of PublishedAbsorption or PublishedReduction is made of it
float Value { get; }                                     // The loss factor to use, the figure itself where the source prints one and the geometric mean of the two ends where it prints a range

class PublishedMetals                                    // The reflectance at normal incidence that one published table gives for eight metals, as the base color of a metallic material
string Source = "https://google.github.io/filament/Filament.md.html";  // The page every row was read from
IReadOnlyList<MetalRow> Rows { get; }                    // The rows, each a metal by the label its source gives it
MetalRow? Find(string name);                             // The row of a label, or nothing where the table has none

record MetalRow                                          // A metal's reflectance at normal incidence as a published table gives it
MetalRow(string Name, string Source, Vector3 Color);
string Name { get; init; }                               // The metal, by the label its source gives it, in lower case
string Source { get; init; }                             // Where the figures were read, a page's address
Vector3 Color { get; init; }                             // The reflectance in red, green and blue, each from zero to one, sRGB encoded as a base color is
Vector3 Linear { get; }                                  // The reflectance in linear light, each channel decoded from sRGB, which is the F0 a SurfaceResponse function takes

class PublishedRoughness                                 // The roughness that a published fit of measured metals gives for six of them, as the Beckmann slope the fit printed and the GGX roughness that matches its lobe
string Source = "J. Ngan, F. Durand and W. Matusik, Experimental Analysis of BRDF Models, Eurographics Symposium on Rendering 2005, supplement Complete Fitting Results";  // The document every row was read from
IReadOnlyList<RoughnessRow> Rows { get; }                // The rows, each a metal by the name its source gives it
RoughnessRow? Find(string name);                         // The row of a name, or nothing where the source has none
float GgxAlpha(float slope);                             // The GGX alpha whose lobe lies nearest a Beckmann lobe of a slope, by the fit the remarks describe
double Misfit(double alpha, double slope);               // The mean squared difference of the cube roots of the GGX and the Beckmann distributions, over the half angles from zero to twice the slope, 201 of them

record RoughnessRow                                      // A metal's roughness as a published fit gives it
RoughnessRow(string Name, string Source, float BeckmannSlope, float FitError);
string Name { get; init; }                               // The material, by the name its source gives it
string Source { get; init; }                             // Where the figures were read, a document and the place in it
float BeckmannSlope { get; init; }                       // The slope m of the Cook-Torrance fit, above zero
float FitError { get; init; }                            // The error the source prints for that fit
float Alpha { get; }                                     // The GGX alpha that matches the lobe, as GgxAlpha fits it
float Roughness { get; }                                 // The roughness to give a material, the square root of Alpha since Alpha squares it

class MaterialFile                                       // A material as a JSON file of its own beside its pictures, so a folder of materials stands without a glTF to carry them
string Format = "material/1";                            // The value of the file's format
string Extension = ".material.json";                     // The extension a material file is named with
MaterialDescription Read(string json, string path);      // Reads a material from its file's text
string Write(MaterialDescription material, string path);  // Writes a material as its file's text, each field the description holds

class MaterialImport                                     // The materials of a glTF 2.0 file read into descriptions, its factors, its alpha mode and its textures by the roles glTF gives them, with the extensions the description holds
IReadOnlyList<MaterialDescription> FromGltf(string json, string path);  // Every material of a glTF file, in the order of its materials
MaterialDescription FromGltf(JsonElement root, int index, string path);  // A material of a glTF file already parsed, by its index

class TextureCollection                                  // A texture collection's manifest read, the textures.json scripts/textures.py builds a collection by and writes back into, or the listing it writes beside an entry built elsewhere
IReadOnlyList<TextureEntry> Read(string json, string path);  // The entries of a manifest, in its order

record TextureEntry                                      // An entry of a texture collection, its pictures and what the build wrote of it into the manifest
TextureEntry(string Name, TextureKind Kind, MaterialPicture Albedo, MaterialPicture Normal, MaterialPicture Surface);
string Name { get; init; }                               // The entry's name, which its folder is named by
TextureKind Kind { get; init; }                          // The recipe it was built by
MaterialPicture Albedo { get; init; }                    // The color and opacity, BC7 in sRGB
MaterialPicture Normal { get; init; }                    // The tangent-space normal's X and Y, BC5
MaterialPicture Surface { get; init; }                   // The occlusion, roughness, metallic and translucency, BC7
MaterialPicture? Depth { get; init; }                    // A bark's depth for parallax occlusion, BC4, or nothing for another kind
(int Width, int Height)? Size { get; init; }             // The albedo's width and height in texels, or nothing where the manifest does not say
Vector3? MeanColor { get; init; }                        // The mean color of the albedo's opaque texels in linear numbers, or nothing where the manifest does not say
Vector4? MeanSurface { get; init; }                      // The mean occlusion, roughness, metallic and translucency over the albedo's opaque texels, or nothing where the manifest does not say
IReadOnlyList<(float U, float V, float Width, float Height)> LeafBoxes { get; init; }  // Where each leaf of a leaf atlas is, the share of the atlas's width and height from its left and top and the share it spans, or none where the manifest gives none
(float Across, float Down)? Meters { get; init; }        // A tile's repeat in meters across and down, or nothing where the manifest does not say
bool Waiting { get; init; }                              // Whether the manifest marks the entry waiting, its files in the collection's waiting folder
MaterialDescription Description();                       // The material the entry stands for, its factors one so its pictures carry the values, masked where its kind is cut out

enum TextureKind                                         // What an entry of a texture collection is drawn as, the recipe it was built by
Tile = 0,                                                // A tile that repeats, an entry the manifest gives no kind
Bark = 1,                                                // A bark that tiles round a stem and along it, with a depth for parallax occlusion
Leaves = 2,                                              // An atlas of leaves cut out over nothing
Grass = 3,                                               // A card of grass blades cut out over nothing, their roots along its bottom edge

record struct MaterialMeans                              // A material's means over its surface, which a far card, a picture of many surfaces at once, or a field of the scene's light is painted with where the pictures themselves are too fine to read
int LongestSide = 64;                                    // The longest side of the level the means are read from, the first level of each picture that fits it, so a picture's cost is a few thousand texels whatever its size
MaterialMeans(Vector3 Color, float Opacity, float Occlusion, float Roughness, float Metallic, float DiffuseTransmission, float Clearcoat = 0f, float ClearcoatRoughness = 0f, Vector3 SheenColor = default, float SheenRoughness = 0f, float AnisotropyStrength = 0f, float SpecularStrength = 1f, float Thickness = 0f);
Vector3 Color { get; init; }                             // The base color's mean in linear numbers, over the texels the opacity covers
float Opacity { get; init; }                             // The share of the surface the opacity covers, one for an opaque material
float Occlusion { get; init; }                           // The occlusion's mean as the material applies it, one for none
float Roughness { get; init; }                           // The perceptual roughness's mean
float Metallic { get; init; }                            // The metallic's mean
float DiffuseTransmission { get; init; }                 // The diffuse transmission's mean
float Clearcoat { get; init; }                           // The clear coat's mean, none where the material has no coat
float ClearcoatRoughness { get; init; }                  // The clear coat's perceptual roughness's mean
Vector3 SheenColor { get; init; }                        // The sheen color's mean in linear numbers, black where the material has no sheen
float SheenRoughness { get; init; }                      // The sheen's perceptual roughness's mean
float AnisotropyStrength { get; init; }                  // The anisotropy strength's mean, which is no mean of the direction, since directions of opposite ways average to none
float SpecularStrength { get; init; }                    // The specular strength's mean, one for a material that gives no strength
float Thickness { get; init; }                           // The thickness's mean in meters, zero for a thin-walled material
MaterialMeans Of(MaterialDescription material, IMaterialFiles files);  // The means of a material, its pictures read through the engine's files

interface IMaterialFiles                                 // The engine's files, by the paths a material's pictures name, the one thing the module asks of an engine
byte[] ReadAllBytes(string path);                        // The whole file at a path
(byte[] Rgba, int Width, int Height)? Decode(string path, byte[] file);  // A picture of a format the module does not read, as PNG or JPEG, decoded by the engine, or nothing where the engine reads none of it either

class SurfaceResponse                                    // How a lit surface sends its light back, the terms of a microfacet response and the two forms a probe's ray takes it in where it meets a surface, written down as they stand until a room read against its traced reference chooses between them
float LeastRoughnessFullPrecision = 0.045f;              // The least perceptual roughness a response computed in single precision takes, 0.045, as Filament's material model holds it, a smaller one's distribution passing what the precision keeps
float LeastRoughnessHalfPrecision = 0.089f;              // The least perceptual roughness a response computed in half precision takes, 0.089, as Filament's material model holds it
float ClearcoatReflectance = 0.04f;                      // The reflectance at normal incidence of a clear coat, that of a dielectric of index 1.5, which KHR_materials_clearcoat fixes rather than reading from the material
float Alpha(float roughness, float floor = 0f);          // The alpha of a perceptual roughness, held to a floor and squared
float Distribution(float nh, float alpha);               // GGX's distribution of microfacet normals at the half way's cosine to the normal
float Visibility(float nv, float nl, float alpha);       // Smith's height-correlated visibility, G over 4 nl nv
float Fresnel(float f0, float f90, float vh);            // Schlick's Fresnel, from a reflectance head on to one at a grazing angle
Vector3 Fresnel(Vector3 f0, float f90, float vh);        // Schlick's Fresnel for a reflectance of each channel
float Lambert();                                         // Lambert's diffuse term, one over pi
float Burley(float alpha, float nv, float nl, float lh);  // Burley's diffuse term, which darkens a smooth surface's edges and lightens a rough one's
Vector3 F0(Vector3 baseColor, float metallic, float reflectance);  // The reflectance at normal incidence of a surface, the dielectric's reflectance moved toward the base color by how metal it is
Vector3 DielectricF0(float reflectance, Vector3 specularColor, float specular);  // A dielectric's reflectance at normal incidence as KHR_materials_specular gives it, the reflectance times the specular color held to one in each channel, times the strength
Vector3 F0(Vector3 baseColor, float metallic, float reflectance, Vector3 specularColor, float specular);  // The reflectance at normal incidence of a surface under KHR_materials_specular, the dielectric's moved toward the base color by how metal it is, which the specular does not reach
float F90(float metallic, float specular);               // The reflectance at a grazing angle of a surface under KHR_materials_specular, the specular strength for a dielectric and one for a metal, mixed by how metal it is
Vector3 AttenuationCoefficient(Vector3 attenuationColor, float attenuationDistance);  // How fast a medium absorbs light in each channel, per meter, from the color white light turns into at an attenuation distance, as KHR_materials_volume derives it
Vector3 VolumeTransmittance(float thickness, Vector3 attenuationColor, float attenuationDistance);  // The share of light that survives a path through a medium, Beer's law with the extension's parameters, the attenuation color raised to the path's length in attenuation distances
(float Scale, float Bias) SplitSum(float roughness, float nv);  // Karis's fit of the split sum, the scale on a reflectance and the bias added to it that give the share of the light from all around a surface reflects toward the eye
(float Scale, float Bias) SplitSumIntegrated(float roughness, float nv, int samples = 1024);  // The split sum integrated by importance sampling GGX, the scale and the bias of SplitSum without a fit, for a table an engine samples
float DirectionalAlbedo(float roughness, float nv);      // The share of the light a white specular lobe, its Fresnel held at one, sends back to the eye, the part of the light it is given that the lobe keeps
Vector3 EnergyCompensation(Vector3 f0, float roughness, float nv);  // The factor that gives back the light a single bounce lobe loses to masking, by the multiple scattering Turquin gives, which a reflectance of one returns in full and a darker one in part
float ClearcoatWeight(float clearcoat, float cosine);    // The share of the light that the clear coat takes from what lies under it, the coat's factor times its Fresnel, so the layers below keep one less this
float ClearcoatLobe(float clearcoatRoughness, float nv, float nl, float nh, float floor = 0f);  // The clear coat's specular lobe of a lamp, GGX's distribution times Smith's visibility at the coat's own roughness, with no Fresnel, which ClearcoatWeight carries
(float Below, float Coat) ClearcoatShares(float clearcoat, float clearcoatRoughness, float nv);  // What a clear coat does to the light from all around, the share the layers below keep and the share the coat sends back whole to the eye
float SheenDistribution(float nh, float alpha);          // Charlie's distribution of a sheen's fibers at the half way's cosine to the normal, which is greatest toward a grazing half way where GGX's is greatest along the normal
float SheenVisibility(float nv, float nl);               // Neubelt and Pettineo's visibility for a sheen, one over four times what the two cosines leave out of one, which has no roughness in it
float SheenLobe(float sheenRoughness, float nv, float nl, float nh, float floor = 0.045f);  // The sheen's specular lobe of a lamp, Charlie's distribution times Neubelt's visibility, with no Fresnel and no color, which the sheen's color carries
float SheenAlbedo(float sheenRoughness, float nv);       // The share of the light from all around the sheen's lobe sends back to the eye with a color of one, the lobe's cosine weighted integral, read from a 33 by 33 table of the lobe
float SheenScaling(Vector3 sheenColor, float sheenRoughness, float nv, float nl);  // The share the base keeps under a sheen, one less the sheen color's largest channel times the sheen's albedo, as KHR_materials_sheen scales the base
float SheenScaling(Vector3 sheenColor, float sheenRoughness, float nv);  // The share the base keeps under a sheen for light from all around
(float Along, float Across) AnisotropicAlphas(float roughness, float strength, float floor = 0f);  // The two alphas of an anisotropic lobe, along the direction the highlight stretches and across it, as KHR_materials_anisotropy gives them
Vector2 AnisotropicDirection(float red, float green, float rotation);  // The direction an anisotropic lobe stretches along in the surface's tangent plane, from the anisotropy picture's red and green and the material's rotation, as the extension gives it
float AnisotropicDistribution(Vector3 half, float alphaAlong, float alphaAcross);  // Burley's anisotropic GGX distribution at a half way in the surface's frame
float AnisotropicVisibility(Vector3 eye, Vector3 light, float alphaAlong, float alphaAcross);  // Smith's height-correlated visibility for the anisotropic lobe, G over 4 nl nv, with the vectors in the surface's frame
float AnisotropicLobe(float roughness, float strength, Vector3 eye, Vector3 light, float floor = 0f);  // The anisotropic specular lobe of a lamp, the distribution times the visibility with no Fresnel, in the surface's frame
float AnisotropicRoughness(float roughness, float strength);  // The perceptual roughness of the isotropic lobe that stands for an anisotropic one where only the eye's angle is known, as light from all around is read
(Vector3 Diffuse, Vector3 Glossy) HitShares(SurfaceResponse.HitForm form, Vector3 paint, float metallic, float roughness, float reflectance, float nv, bool multipleScattering = true, float clearcoat = 0f, float clearcoatRoughness = 0f, Vector3 sheenColor = default, float sheenRoughness = 0f, float anisotropy = 0f, float specular = 1f, Vector3? specularColor = null);  // The weights a probe's ray gives a surface it meets in a form, the diffuse color that takes the light from all around and the glossy share that takes the light along the mirror way

class Prototypes                                         // The prototype materials a level is blocked out with, a grid of a meter's cells tinted by a color for each part of a level, so a reader tells what each surface is for before it has textures of its own
float Roughness = 0.85f;                                 // The roughness of every prototype
int PixelsPerMeter = 1024;                               // The pixels a meter of the grid has where a picture is drawn at a surface's size
IReadOnlyList<string> Names { get; }                     // The names of the parts of a level a prototype is for, in the order of the table
IReadOnlyDictionary<string, Vector3> Colors { get; }     // Each prototype's color by its name, as sRGB numbers from zero to one
Vector3 Face { get; }                                    // The grid's face, all but white, as sRGB numbers
Vector3 Line { get; }                                    // The grid's lines a meter and a half meter apart and its mark, as sRGB numbers
Vector3 Fine { get; }                                    // The grid's lines a quarter of a meter apart, as sRGB numbers
Vector3 SrgbColor(string name);                          // A prototype's color as sRGB numbers, white for a name the table has none of
Vector3 Tint(string name);                               // A prototype's color in linear numbers, the factor its grid is multiplied by
MaterialDescription Description(string name, string grid);  // A prototype as a material, its tint the base color over the grid's picture, rough and not metal
byte[] Grid(int pixelsPerMeter);                         // The grid's cell in its own tones, four bytes a pixel in sRGB, rows from the top
byte[] Grid(int pixelsPerMeter, Vector3 face, Vector3 line, Vector3 fine);  // The grid's cell in the tones given, four bytes a pixel in sRGB, rows from the top
byte[] Picture(string name, int pixelsPerMeter);         // A prototype's picture as a level editor shows it, the grid tinted by the prototype's color as its material multiplies its texture, four bytes a pixel in sRGB, rows from the top
byte[] Picture(Vector3 color, int pixelsPerMeter, Vector3 face, Vector3 line, Vector3 fine);  // The grid in the tones given tinted by a color, each pixel decoded from sRGB, multiplied by the color in linear light and encoded again, as a material samples and multiplies its texture

enum ColorSpace                                          // How a picture's numbers in red, green and blue stand for light
Linear = 0,                                              // A number is proportional to the light, as a roughness, a normal or a mask is
Srgb = 1,                                                // A number is encoded by the sRGB transfer function, as a color picked or photographed is, and a GPU decodes it to linear light as it samples

class Ktx2                                               // A KTX2 file's picture, its format, color space, size and levels, read from the file's bytes
PictureFormat Format { get; }                            // How the texels are stored
ColorSpace ColorSpace { get; }                           // Whether red, green and blue are sRGB or linear, as the file's format says
int Width { get; }                                       // The width of level 0 in texels
int Height { get; }                                      // The height of level 0 in texels
IReadOnlyList<byte[]> Levels { get; }                    // Each level's texels in Format, level 0 first
(int Width, int Height) LevelSize(int level);            // A level's width and height in texels
byte[] Decode(int level = 0);                            // A level decoded to four bytes a texel, as Decode gives it
Half[] DecodeHdr(int level = 0);                         // A level of BC6H decoded to four half-precision floats a texel, as DecodeHdr gives it
Ktx2 Read(ReadOnlySpan<byte> file);                      // Reads a KTX2 file from its bytes

class Ktx2Writer                                         // A picture written as a KTX2 file of BC7 blocks with its levels down to a texel, the bytes scripts/textures.py writes for the same picture, so an engine makes a texture at run time without the script
byte[] Encode(byte[] rgba, int width, int height, ColorSpace colorSpace);  // A picture as a KTX2 file of BC7 blocks with all its levels
byte[] Encode(byte[] rgba, int width, int height, PictureFormat format, ColorSpace colorSpace);  // A picture as a KTX2 file of BC7, of BC1 of its opaque color at half BC7's size, of BC3 of its color and alpha at BC7's size, of BC5 of its red and green as a normal holds them, or of BC4 of its red as a depth does, with all its levels
byte[] EncodeSurface(byte[] surface, byte[] normal, int width, int height);  // A surface as a KTX2 file of BC7, linear, with all its levels, its roughness in green at each level widened by the slope variance the normal map's levels lose, as scripts/textures.py writes a surface beside the normal map of the same size
byte[] EncodeHdr(Half[] rgba, int width, int height);    // A picture of half-precision floats as a KTX2 file of unsigned BC6H blocks with all its levels, the bytes scripts/textures.py --format bc6h writes for the same picture

class PictureQuality                                     // How near a picture decoded from blocks comes to the picture it was encoded from, as a peak signal to noise ratio, whole, for the blocks written in each BC7 mode, or for BC6H's floats
double Psnr(ReadOnlySpan<byte> source, ReadOnlySpan<byte> decoded, int channels = 4);  // The peak signal to noise ratio of a decoded picture against its source, over the first channels of each texel
double PsnrHdr(ReadOnlySpan<Half> source, ReadOnlySpan<Half> decoded);  // The peak signal to noise ratio of a picture of half-precision floats decoded from BC6H against its source, taken on the values mapped by x over one plus x, over the red, green and blue of each texel
(int Blocks, double Psnr)[] Bc7ByMode(ReadOnlySpan<byte> source, ReadOnlySpan<byte> blocks, int width, int height);  // The figure of the blocks of a BC7 picture written in each of the eight modes, taken against the source over the texels those blocks hold

class Texels                                             // A picture's texels in a PictureFormat, their size and their decoding to four bytes a texel
int BlockBytes(PictureFormat format);                    // How many bytes a block of the format holds, or 4 for a texel of Rgba8
long ByteCount(PictureFormat format, int width, int height);  // How many bytes a picture of the size holds in the format, in whole blocks
byte[] Decode(PictureFormat format, ReadOnlySpan<byte> data, int width, int height);  // The texels decoded to four bytes each, red, green, blue and alpha, rows from the top, as a GPU samples the format before any sRGB is decoded
Half[] DecodeHdr(PictureFormat format, ReadOnlySpan<byte> data, int width, int height);  // The texels of a high dynamic range format decoded to four half-precision floats each, red, green, blue and an alpha of one, rows from the top

enum PictureFormat                                       // How a picture's texels are stored, plain or in the blocks a GPU samples as they are
Rgba8 = 0,                                               // Four bytes a texel, red, green, blue and alpha
Bc1 = 1,                                                 // BC1, 8 bytes a block, two colors of 5, 6 and 5 bits and the two between them, or one between them and a transparent black where the first color is not the greater
Bc1Rgb = 2,                                              // BC1 read with no alpha, the transparent black of Bc1 an opaque one, as a format of red, green and blue alone samples it
Bc4 = 3,                                                 // BC4, 8 bytes a block, one channel of eight levels between two ends
Bc5 = 4,                                                 // BC5, 16 bytes a block, two channels, each a Bc4 block
Bc7 = 5,                                                 // BC7, 16 bytes a block, four channels in one of eight modes the block chooses
Bc3 = 6,                                                 // BC3, 16 bytes a block, an alpha of eight levels between two ends as a Bc4 block holds one, then red, green and blue as a Bc1Rgb block holds them
Bc6h = 7,                                                // BC6H, 16 bytes a block, red, green and blue as unsigned half-precision floats, in one of fourteen modes the block chooses
Bc6hSigned = 8,                                          // BC6H with values of either sign, the same blocks read as signed half-precision floats
```
