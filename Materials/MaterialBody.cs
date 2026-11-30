namespace Materials;

/// <summary>
/// What a thing made of the surface is as a body, how heavy, how rough, how lively and how stiff.
/// </summary>
/// <remarks>
/// <see cref="Friction"/> is the coefficient of one surface of the material sliding on another of
/// it, which an engine mixes with the other body's by the rule it has, and <see cref="Bounce"/> is
/// the share of the speed a body keeps on leaving it, from zero to one. The module gives the
/// numbers and leaves the mixing to the engine.
/// </remarks>
/// <param name="Density">The mass of a cubic meter in kilograms, above zero.</param>
/// <param name="Friction">The coefficient of friction, zero or more.</param>
/// <param name="Bounce">The share of speed kept on leaving the surface, zero to one.</param>
/// <param name="Hardness">Young's modulus in pascals, above zero.</param>
public sealed record MaterialBody(float Density, float Friction, float Bounce, float Hardness)
{
    /// <summary>Each rule the body breaks, a sentence each, or none.</summary>
    public IReadOnlyList<string> Problems()
    {
        var problems = new List<string>();
        if (!(Density > 0 && float.IsFinite(Density)))
            problems.Add($"{nameof(Density)} is {Density}, where a finite number above zero belongs.");
        if (!(Friction >= 0 && float.IsFinite(Friction)))
            problems.Add($"{nameof(Friction)} is {Friction}, where a finite number of zero or more belongs.");
        if (!(Bounce >= 0 && Bounce <= 1))
            problems.Add($"{nameof(Bounce)} is {Bounce}, where 0 to 1 belongs.");
        if (!(Hardness > 0 && float.IsFinite(Hardness)))
            problems.Add($"{nameof(Hardness)} is {Hardness}, where a finite number above zero belongs.");
        return problems;
    }
}
