using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace Enigma.Icons.Avalonia;

/// <summary>
/// One parsed <see cref="Geometry"/> and stroke brush per layer, per glyph, so a repeated render pass
/// parses nothing at all.
/// </summary>
/// <remarks>
/// <para>
/// The key is the <see cref="IconGlyph"/> itself, <b>not</b> its path string. That is what makes the
/// cache free of an invalidation surface: <see cref="IconGlyph"/> is immutable, and both
/// <c>PhosphorIconSet</c> and <c>SvgIconSet</c> hand out a cached, reference-equal instance per
/// (icon, variant) — so a given key can never come to mean different geometry or paint.
/// </para>
/// <para>
/// The table's keys are weak, so a custom <see cref="IIconSet"/> that goes out of scope takes its
/// glyphs — and their geometry — with it. Nothing here roots anything.
/// </para>
/// <para>
/// Layers are parsed <b>eagerly, all of them</b>, on the first request for a glyph: the array is
/// index-aligned with <see cref="IconGlyph.Layers"/>, including layers a paint pass skips (a
/// <c>fill="none"</c> spacer). One consequence is deliberate — a glyph with one malformed layer now
/// paints nothing rather than painting the layers that precede the bad one. Half a broken glyph was
/// never the intended output, and <see cref="Icon.Render"/> still swallows the failure.
/// </para>
/// </remarks>
internal static class IconGeometryCache
{
    private static readonly ConditionalWeakTable<IconGlyph, CachedLayer[]> Entries = new ConditionalWeakTable<IconGlyph, CachedLayer[]>();

    // Held in a field rather than passed as a method group: the conversion would allocate a delegate
    // on every call, on the very path this cache exists to keep allocation-free.
    private static readonly ConditionalWeakTable<IconGlyph, CachedLayer[]>.CreateValueCallback Factory = ParseLayers;

    /// <summary>
    /// The glyph's layers, parsed, in layer order — resolved on the first call, returned
    /// reference-equal on every call after it.
    /// </summary>
    /// <param name="glyph">The glyph to resolve. Must not be null.</param>
    /// <returns>One <see cref="CachedLayer"/> per entry of <see cref="IconGlyph.Layers"/>, same order.</returns>
    /// <remarks>
    /// Propagates whatever <see cref="Geometry.Parse(string)"/> throws on malformed path data; the
    /// failed glyph is simply not added to the table, so a later call re-attempts the parse.
    /// </remarks>
    internal static CachedLayer[] GetLayers(IconGlyph glyph)
        => Entries.GetValue(glyph, Factory);

    private static CachedLayer[] ParseLayers(IconGlyph glyph)
    {
        var layers = new CachedLayer[glyph.Layers.Count];
        for (int i = 0; i < layers.Length; i++)
        {
            IconLayer layer = glyph.Layers[i];
            layers[i] = new CachedLayer(LayerGeometry.Parse(layer), IconGlyphExtensions.ParseStrokeBrush(layer));
        }

        return layers;
    }
}

/// <summary>What the render pass needs of one layer and would otherwise parse on every frame.</summary>
/// <param name="Geometry">The layer's path.</param>
/// <param name="StrokeBrush">
/// The colour the layer names for its stroke, or null when it takes the control's own brush.
/// Immutable, so sharing one instance between controls and threads is safe.
/// </param>
internal readonly record struct CachedLayer(Geometry Geometry, IImmutableSolidColorBrush? StrokeBrush);
