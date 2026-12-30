using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Enigma.Icons.AppIconStudio.Design;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.AppIconStudio.Services;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Enigma.Icons.Phosphor;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>
/// The root ViewModel's synchronous behaviour — the state the constructor leaves behind, the design
/// controls, and how it follows its catalog. The catalog's own rules are in
/// <see cref="IconCatalogViewModelTests"/>.
/// </summary>
/// <remarks>
/// <c>[AvaloniaFact]</c> throughout: the ViewModel owns a <c>DispatcherTimer</c> and renders its first
/// preview in the constructor, so it needs both a dispatcher and the Skia backend. Re-renders are
/// debounced through that timer and are deliberately not asserted here — a dispatcher timer cannot be
/// advanced from a test without sleeping, and what the debounce coalesces is already covered by the
/// rasterizer's own tests.
/// </remarks>
public sealed class MainWindowViewModelTests
{
    [AvaloniaFact]
    public void Constructor_StartsFromTheReferenceDesign()
    {
        MainWindowViewModel vm = TestStudio.Create();

        Assert.Equal("markdown-logo", vm.Catalog.ActiveIcon.Name);
        Assert.Equal(PhosphorWeight.Fill, vm.SelectedWeight.Weight);
        Assert.Equal(PlateFillMode.Solid, vm.SelectedFillMode.Mode);
        Assert.Equal(Color.FromRgb(0x3B, 0x72, 0xF0), vm.PrimaryColor);
        Assert.Equal(Colors.White, vm.GlyphColor);
        Assert.Equal(IconDesign.DefaultCornerRadiusRatio, vm.CurrentDesign.CornerRadiusRatio);
        Assert.Equal(IconDesign.DefaultGlyphScale, vm.CurrentDesign.GlyphScale);
    }

    [AvaloniaFact]
    public void Constructor_RendersThePreviewAndTheThumbnailStrip()
    {
        MainWindowViewModel vm = TestStudio.Create();

        Assert.NotNull(vm.PreviewImage);
        Assert.Equal(
            new PixelSize(MainWindowViewModel.PreviewSizePx, MainWindowViewModel.PreviewSizePx),
            vm.PreviewImage!.PixelSize);

        Assert.Equal([64, 48, 32, 16], vm.Thumbnails.Select(t => t.SizePx));

        foreach (IconThumbnail thumbnail in vm.Thumbnails)
        {
            Assert.Equal(new PixelSize(thumbnail.SizePx, thumbnail.SizePx), thumbnail.Image.PixelSize);
        }
    }

    [AvaloniaFact]
    public void Constructor_ListsTheWholeCatalogAndDescribesTheDesign()
    {
        MainWindowViewModel vm = TestStudio.Create();

        Assert.Equal(PhosphorIconNames.All.Count, vm.Catalog.FilteredIcons.Count);
        Assert.True(vm.Catalog.HasResults);
        Assert.Contains("markdown-logo", vm.StatusText, StringComparison.Ordinal);
        Assert.Contains("Fill", vm.StatusText, StringComparison.Ordinal);
    }

    [AvaloniaFact]
    public async Task PickingAnIconInTheCatalog_ReachesTheNextExport()
    {
        using var temp = new TempDirectory();
        MainWindowViewModel vm = TestStudio.Create();
        await vm.Output.ChooseFolderAsync(temp.Path);

        vm.Catalog.SelectedIcon = vm.Catalog.FilteredIcons.First(e => e.Name == "rocket");

        Assert.Equal(PhosphorIcon.Rocket, vm.BuildExportRequest().Design.Icon);
    }

    [AvaloniaFact]
    public void IsGradient_FollowsTheFillMode()
    {
        MainWindowViewModel vm = TestStudio.Create();

        Assert.False(vm.IsGradient);

        vm.SelectedFillMode = vm.FillModes.First(m => m.Mode == PlateFillMode.LinearGradient);

        Assert.True(vm.IsGradient);
    }

    [AvaloniaFact]
    public void Weights_CoverAllSixInDeclarationOrder()
    {
        MainWindowViewModel vm = TestStudio.Create();

        Assert.Equal(
            [
                PhosphorWeight.Thin,
                PhosphorWeight.Light,
                PhosphorWeight.Regular,
                PhosphorWeight.Bold,
                PhosphorWeight.Fill,
                PhosphorWeight.Duotone,
            ],
            vm.Weights.Select(w => w.Weight));
    }

    [AvaloniaFact]
    public void Constructor_RequiresEveryDependency()
    {
        var rasterizer = new AvaloniaIconRasterizer();
        var exporter = new IconExporter(rasterizer);
        var catalog = new IconCatalogViewModel();
        var picker = new FakeFolderPicker();
        var probe = new FakeFolderProbe();
        var output = new OutputViewModel(picker, probe, TimeProvider.System);
        var logger = new RecordingLogger<MainWindowViewModel>();

        // null! is the point of these: they force the nulls a nullable-aware caller cannot pass, so
        // the runtime guards are exercised rather than only the compiler's (SPEC §2.3).
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(null!, exporter, catalog, output, logger));
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(rasterizer, null!, catalog, output, logger));
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(rasterizer, exporter, null!, output, logger));
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(rasterizer, exporter, catalog, null!, logger));
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(rasterizer, exporter, catalog, output, null!));
        Assert.Throws<ArgumentNullException>(() => new OutputViewModel(null!, probe, TimeProvider.System));
        Assert.Throws<ArgumentNullException>(() => new OutputViewModel(picker, null!, TimeProvider.System));
        Assert.Throws<ArgumentNullException>(() => new OutputViewModel(picker, probe, null!));
        Assert.Throws<ArgumentNullException>(() => new AvaloniaFolderPicker(null!));
    }
}
