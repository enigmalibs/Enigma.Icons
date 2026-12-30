using Avalonia.Media;

namespace Enigma.Icons.Avalonia;

/// <summary>
/// The one place a layer's path data becomes an Avalonia <see cref="Geometry"/>.
/// </summary>
/// <remarks>
/// Every conversion goes through here because <see cref="Geometry.Parse(string)"/> alone loses
/// <see cref="IconLayer.FillRule"/>: Avalonia fills even-odd unless told otherwise, SVG fills nonzero,
/// so artwork whose subpaths overlap would show holes where it should be solid.
/// </remarks>
internal static class LayerGeometry
{
    /// <summary>Parses a layer's path data with the layer's own fill rule.</summary>
    /// <param name="layer">The layer to parse. Must not be null.</param>
    /// <returns>A fresh geometry.</returns>
    /// <remarks>
    /// Propagates whatever <see cref="Geometry.Parse(string)"/> throws on malformed path data. The
    /// rule is a prefix of the path mini-language, so path data that already carries its own
    /// <c>F0</c>/<c>F1</c> keeps it: the later token wins.
    /// </remarks>
    internal static Geometry Parse(IconLayer layer)
        => Geometry.Parse((layer.FillRule == IconFillRule.EvenOdd ? "F0 " : "F1 ") + layer.PathData);
}
