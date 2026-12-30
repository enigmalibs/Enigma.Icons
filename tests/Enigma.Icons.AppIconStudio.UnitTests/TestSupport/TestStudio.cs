using System.Threading.Tasks;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.AppIconStudio.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Enigma.Icons.AppIconStudio.UnitTests.TestSupport;

/// <summary>
/// Builds the studio's root ViewModel the way the container does, on the real rasterizer and the real
/// disk. Only the clock is replaced, so that no test waits for a debounce.
/// </summary>
internal static class TestStudio
{
    /// <summary>A studio with the parts a test does not care about filled in.</summary>
    /// <param name="picker">The folder picker, or null for one that never chooses anything.</param>
    /// <param name="rasterizer">The rasterizer, or null for the real one.</param>
    /// <param name="logger">The logger, or null for none.</param>
    public static MainWindowViewModel Create(
        FakeFolderPicker? picker = null,
        IIconRasterizer? rasterizer = null,
        ILogger<MainWindowViewModel>? logger = null)
    {
        rasterizer ??= new AvaloniaIconRasterizer();

        return new MainWindowViewModel(
            rasterizer,
            new IconExporter(rasterizer),
            new IconCatalogViewModel(),
            new OutputViewModel(
                picker ?? new FakeFolderPicker(),
                new FolderProbe(),
                new ManualTimeProvider { FiresImmediately = true }),
            logger ?? NullLogger<MainWindowViewModel>.Instance);
    }

    /// <summary>Types a folder and waits until the ViewModel knows whether it exists.</summary>
    public static Task ChooseFolderAsync(this OutputViewModel output, string path)
    {
        output.OutputDirectory = path;

        return output.FolderCheck;
    }
}
