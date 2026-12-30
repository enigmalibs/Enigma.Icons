using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Icons.Phosphor.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Phosphor.UnitTests;

/// <summary>
/// <see cref="IIconSet"/> documents one rule for how an icon name may be spelled, so
/// <see cref="PhosphorIconSet"/> must find an icon under every spelling that finds it in a
/// <see cref="SvgIconSet"/>. The counterpart of <see cref="VariantParityTests"/> for names.
/// </summary>
public sealed class IconNameParityTests
{
    /// <summary>An <see cref="SvgIconSet"/> with the same names, each glyph drawing its own index.</summary>
    private static readonly SvgIconSet Reference = SvgIconSet.FromSvgSources(
        PhosphorIconNames.All.Select((name, index) => KeyValuePair.Create(name, $"<svg><path d=\"M{index},0Z\" /></svg>")));

    public static TheoryData<string> Spellings => new()
    {
        "kebab-case", "UPPER-KEBAB-CASE", "snake_case", "UPPER_SNAKE_CASE", "with spaces", "WITH SPACES",
        "PascalCase", "Pascal_Snake_Case", "  padded  ", "\tPADDED_SNAKE\n", "--extra--separators--",
    };

    [Theory]
    [MemberData(nameof(Spellings))]
    public void EveryIcon_IsFoundInBothSetsUnderEverySpelling(string style)
    {
        var violations = new ViolationLog();

        for (int i = 0; i < PhosphorIconNames.All.Count; i++)
        {
            string spelling = Spell((PhosphorIcon)i, style);

            if (!PhosphorIconSet.Instance.TryGetGlyph(spelling, null, out IconGlyph? glyph)
                || !ReferenceEquals(glyph, PhosphorIconSet.Instance.GetGlyph((PhosphorIcon)i)))
            {
                violations.Add("Phosphor: '{0}'", spelling);
            }

            if (!Reference.TryGetGlyph(spelling, null, out IconGlyph? reference)
                || reference?.Layers[0].PathData != $"M{i},0Z")
            {
                violations.Add("SvgIconSet: '{0}'", spelling);
            }
        }

        violations.AssertEmpty(style);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("-")]
    [InlineData("_")]
    [InlineData("not-an-icon")]
    [InlineData("ADDRESSBOOK")]    // no separator and no change of case: nothing says where to split
    [InlineData("address.book")]
    public void ANameNeitherSetKnows_IsAMissInBoth(string name)
    {
        Assert.False(PhosphorIconSet.Instance.TryGetGlyph(name, null, out IconGlyph? glyph));
        Assert.Null(glyph);
        Assert.False(Reference.TryGetGlyph(name, null, out _));

        // The exception echoes what was asked for, not a normalized form of it.
        IconNotFoundException error = Assert.Throws<IconNotFoundException>(() => PhosphorIconSet.Instance.GetGlyph(name));
        Assert.Equal(name, error.IconName);
    }

    private static string Spell(PhosphorIcon icon, string style)
    {
        string kebab = PhosphorIconNames.ToKebabCase(icon);
        string snake = kebab.Replace('-', '_');

        return style switch
        {
            "kebab-case" => kebab,
            "UPPER-KEBAB-CASE" => kebab.ToUpperInvariant(),
            "snake_case" => snake,
            "UPPER_SNAKE_CASE" => snake.ToUpperInvariant(),
            "with spaces" => kebab.Replace('-', ' '),
            "WITH SPACES" => kebab.Replace('-', ' ').ToUpperInvariant(),
            "PascalCase" => icon.ToString(),
            "Pascal_Snake_Case" => string.Join('_', kebab.Split('-').Select(w => char.ToUpperInvariant(w[0]) + w[1..])),
            "  padded  " => $"  {kebab}  ",
            "\tPADDED_SNAKE\n" => $"\t{snake.ToUpperInvariant()}\n",
            "--extra--separators--" => $"--{kebab.Replace("-", "--", StringComparison.Ordinal)}--",
            _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown spelling."),
        };
    }
}
