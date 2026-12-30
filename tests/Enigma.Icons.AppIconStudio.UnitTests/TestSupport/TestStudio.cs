using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;

namespace Enigma.Icons.AppIconStudio.UnitTests.TestSupport;

/// <summary>Builds the studio's root ViewModel the way the container does, on the real rasterizer.</summary>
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
            new OutputViewModel(picker));
    }
}
