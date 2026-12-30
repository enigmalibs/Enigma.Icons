using System.Threading.Tasks;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.AppIconStudio.Services;

namespace Enigma.Icons.AppIconStudio.UnitTests.TestSupport;

/// <summary>
/// Builds the studio's root ViewModel the way the container does, on the real rasterizer and the real
/// disk. Only the clock is replaced, so that no test waits for a debounce.
/// </summary>
internal static class TestStudio
{
    /// <summary>A studio whose folder picker never chooses anything.</summary>
    public static MainWindowViewModel Create() => Create(new FakeFolderPicker());

    /// <summary>A studio on a folder picker the test controls.</summary>
    public static MainWindowViewModel Create(FakeFolderPicker picker)
    {
        var rasterizer = new AvaloniaIconRasterizer();

        return new MainWindowViewModel(
            rasterizer,
            new IconExporter(rasterizer),
            new IconCatalogViewModel(),
            new OutputViewModel(picker, new FolderProbe(), new ManualTimeProvider { FiresImmediately = true }));
    }

    /// <summary>Types a folder and waits until the ViewModel knows whether it exists.</summary>
    public static Task ChooseFolderAsync(this OutputViewModel output, string path)
    {
        output.OutputDirectory = path;

        return output.FolderCheck;
    }
}
