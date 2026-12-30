using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Enigma.Icons.Avalonia.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Avalonia.UnitTests;

/// <summary>
/// A layer's fill rule reaches the geometry on every conversion path. Avalonia's own default is
/// even-odd and SVG's is nonzero, so a dropped rule punches holes into overlapping artwork.
/// </summary>
public sealed class LayerGeometryTests
{
    /// <summary>Inside both squares of <see cref="TestGlyphs.Overlapping"/>.</summary>
    private static readonly Point Overlap = new Point(64, 64);

    /// <summary>Inside the outer square only.</summary>
    private static readonly Point Ring = new Point(16, 16);

    [AvaloniaTheory]
    [InlineData(IconFillRule.NonZero, true)]
    [InlineData(IconFillRule.EvenOdd, false)]
    public void ToGeometry_FillsWithTheLayersRule(IconFillRule rule, bool overlapIsFilled)
        => AssertFill(TestGlyphs.Overlapping(rule).ToGeometry(), overlapIsFilled);

    [AvaloniaTheory]
    [InlineData(IconFillRule.NonZero, true)]
    [InlineData(IconFillRule.EvenOdd, false)]
    public void ToDrawing_FillsWithTheLayersRule(IconFillRule rule, bool overlapIsFilled)
    {
        var root = Assert.IsType<DrawingGroup>(TestGlyphs.Overlapping(rule).ToDrawing(Brushes.Black));

        AssertFill(Assert.IsType<GeometryDrawing>(Assert.Single(root.Children)).Geometry, overlapIsFilled);
    }

    [AvaloniaTheory]
    [InlineData(IconFillRule.NonZero, true)]
    [InlineData(IconFillRule.EvenOdd, false)]
    public void IconControl_FillsWithTheLayersRule(IconFillRule rule, bool overlapIsFilled)
        => AssertFill(
            Assert.Single(IconGeometryCache.GetLayerGeometries(TestGlyphs.Overlapping(rule))),
            overlapIsFilled);

    [AvaloniaFact]
    public void MultiLayerGeometry_KeepsEachChildsOwnRule()
    {
        var glyph = new IconGlyph(
            IconViewBox.Default,
            [
                TestGlyphs.Overlapping(IconFillRule.NonZero).Layers[0],
                TestGlyphs.Overlapping(IconFillRule.EvenOdd).Layers[0],
            ]);

        var group = Assert.IsType<GeometryGroup>(glyph.ToGeometry());

        AssertFill(group.Children[0], overlapIsFilled: true);
        AssertFill(group.Children[1], overlapIsFilled: false);
    }

    private static void AssertFill(Geometry? geometry, bool overlapIsFilled)
    {
        Assert.NotNull(geometry);
        Assert.True(geometry.FillContains(Ring), "the ring between the squares is filled under either rule");
        Assert.Equal(overlapIsFilled, geometry.FillContains(Overlap));
    }
}
