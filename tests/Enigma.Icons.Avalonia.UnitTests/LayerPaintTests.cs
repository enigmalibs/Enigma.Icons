using System.Collections.Generic;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Enigma.Icons.Avalonia.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Avalonia.UnitTests;

/// <summary>
/// The <c>internal</c> per-layer paint decision that <c>ToDrawing</c> and <c>Icon.Render</c> share,
/// asserted directly — it is the single point where the two could drift apart.
/// </summary>
/// <remarks>Reached through the project's <c>InternalsVisibleTo</c>.</remarks>
public sealed class LayerPaintTests
{
    [AvaloniaFact]
    public void UnfilledUnstrokedLayer_IsSkipped()
    {
        var layer = new IconLayer(TestGlyphs.SquarePath, fill: "none");

        bool painted = IconGlyphExtensions.TryGetLayerPaint(
            layer, Brushes.Black, IconGlyphExtensions.ParseStrokeBrush(layer), out IBrush? fill, out IPen? pen);

        Assert.False(painted);
        Assert.Null(fill);
        Assert.Null(pen);
    }

    [AvaloniaFact]
    public void FilledLayer_TakesTheSuppliedBrushAndNoPen()
    {
        var layer = new IconLayer(TestGlyphs.SquarePath);

        bool painted = IconGlyphExtensions.TryGetLayerPaint(
            layer, Brushes.Black, IconGlyphExtensions.ParseStrokeBrush(layer), out IBrush? fill, out IPen? pen);

        Assert.True(painted);
        Assert.Same(Brushes.Black, fill);
        Assert.Null(pen);
    }

    [AvaloniaFact]
    public void StrokedOnlyLayer_TakesAPenAndNoFill()
    {
        var layer = new IconLayer(TestGlyphs.SquarePath, fill: "none", stroke: "#00FF00", strokeWidth: 2.0);

        bool painted = IconGlyphExtensions.TryGetLayerPaint(
            layer, Brushes.Black, IconGlyphExtensions.ParseStrokeBrush(layer), out IBrush? fill, out IPen? pen);

        Assert.True(painted);
        Assert.Null(fill);
        Assert.Equal(2.0, Assert.IsType<Pen>(pen).Thickness);
    }

    [AvaloniaTheory]
    [InlineData("currentColor")]
    [InlineData("currentcolor")]
    public void CurrentColorStroke_TakesTheSuppliedBrush(string paint)
    {
        var layer = new IconLayer(TestGlyphs.SquarePath, fill: "none", stroke: paint);

        bool painted = IconGlyphExtensions.TryGetLayerPaint(
            layer, Brushes.Teal, IconGlyphExtensions.ParseStrokeBrush(layer), out IBrush? fill, out IPen? pen);

        Assert.True(painted);
        Assert.Null(fill);
        Assert.Same(Brushes.Teal, Assert.IsType<Pen>(pen).Brush);
    }

    [AvaloniaFact]
    public void OutlineSvg_RendersThroughTheControlInItsForeground()
    {
        // End to end, in the shape real outline sets ship: parse, look up, render.
        SvgIconSet set = SvgIconSet.FromSvgSources(
        [
            new KeyValuePair<string, string>(
                "minus",
                "<svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"><path d=\"M4,12 L20,12\"/></svg>"),
        ]);
        var icon = new Icon { IconSet = set, IconName = "minus", Foreground = Brushes.Teal };

        GeometryDrawing leaf = Assert.Single(RenderRecorder.Leaves(RenderRecorder.Record(icon, 24, 24)));

        Assert.Null(leaf.Brush);
        Assert.NotNull(leaf.Pen);
        Assert.Equal(Colors.Teal, Assert.IsAssignableFrom<ISolidColorBrush>(leaf.Pen.Brush).Color);
    }

    [AvaloniaFact]
    public void UnspecifiedStrokeWidthCapAndJoin_TakeTheSvgDefaults()
    {
        var layer = new IconLayer(TestGlyphs.SquarePath, stroke: "#000000");

        IconGlyphExtensions.TryGetLayerPaint(
            layer, Brushes.Black, IconGlyphExtensions.ParseStrokeBrush(layer), out _, out IPen? pen);

        var stroke = Assert.IsType<Pen>(pen);
        Assert.Equal(1.0, stroke.Thickness);                  // SVG's default stroke-width
        Assert.Equal(PenLineCap.Flat, stroke.LineCap);        // SVG's butt cap
        Assert.Equal(PenLineJoin.Miter, stroke.LineJoin);     // SVG's default join
    }
}
