using System.Globalization;

namespace Enigma.Icons.AppIconStudio.Export;

/// <summary>
/// The names an export gives its files. The exporter writes them and the window announces them, so
/// both take them from here.
/// </summary>
public static class ExportFileName
{
    /// <summary>The icon's file name, for example <c>app.ico</c>.</summary>
    /// <param name="baseName">The file-name stem.</param>
    /// <returns>The file name, without a directory.</returns>
    public static string Ico(string baseName) => baseName + ".ico";

    /// <summary>A standalone PNG's file name, for example <c>app-256.png</c>.</summary>
    /// <param name="baseName">The file-name stem.</param>
    /// <param name="sizePx">The square edge in pixels.</param>
    /// <returns>The file name, without a directory.</returns>
    public static string Png(string baseName, int sizePx)
        => string.Format(CultureInfo.InvariantCulture, "{0}-{1}.png", baseName, sizePx);
}
