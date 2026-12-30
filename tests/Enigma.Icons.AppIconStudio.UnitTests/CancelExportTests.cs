using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Enigma.Icons.AppIconStudio.Design;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>An export can be stopped while it runs, and stopping it is not a failure.</summary>
public sealed class CancelExportTests
{
    private readonly RecordingLogger<MainWindowViewModel> _logger = new();
    private readonly HookedRasterizer _rasterizer = new();

    [AvaloniaFact]
    public async Task ACancelClickDuringTheFirstFrame_StopsTheExportBeforeTheSecond()
    {
        MainWindowViewModel vm = TestStudio.Create(rasterizer: _rasterizer, logger: _logger);
        using var temp = new TempDirectory();
        await vm.Output.ChooseFolderAsync(temp.Path);

        // Input priority is what a real click has: it runs only if the exporter gives way between frames.
        int frames = 0;
        _rasterizer.Rendering = () =>
        {
            if (++frames == 1)
            {
                Dispatcher.UIThread.Post(() => vm.CancelGenerateCommand.Execute(null), DispatcherPriority.Input);
            }
        };

        Assert.False(vm.CancelGenerateCommand.CanExecute(null));
        Task export = vm.GenerateCommand.ExecuteAsync(null);
        Assert.True(vm.CancelGenerateCommand.CanExecute(null));
        await export;

        Assert.Equal(1, frames);
        Assert.Equal("Export cancelled.", vm.StatusText);
        Assert.Empty(Directory.GetFiles(temp.Path));
        Assert.Empty(_logger.Entries);
        Assert.True(vm.GenerateCommand.CanExecute(null));
        Assert.False(vm.CancelGenerateCommand.CanExecute(null));
    }

    [AvaloniaFact]
    public async Task AfterACancelledExport_TheNextOneCompletes()
    {
        MainWindowViewModel vm = TestStudio.Create(rasterizer: _rasterizer, logger: _logger);
        using var temp = new TempDirectory();
        await vm.Output.ChooseFolderAsync(temp.Path);

        Task cancelled = vm.GenerateCommand.ExecuteAsync(null);
        vm.CancelGenerateCommand.Execute(null);
        await cancelled;
        Assert.Equal("Export cancelled.", vm.StatusText);

        await vm.GenerateCommand.ExecuteAsync(null);

        Assert.StartsWith("Wrote ", vm.StatusText, StringComparison.Ordinal);
        Assert.NotEmpty(Directory.GetFiles(temp.Path));
    }

    /// <summary>The real rasterizer, announcing each frame before it renders it.</summary>
    private sealed class HookedRasterizer : IIconRasterizer
    {
        private readonly AvaloniaIconRasterizer _inner = new();

        public Action? Rendering { get; set; }

        public byte[] RenderPng(IconDesign design, int sizePx)
        {
            Rendering?.Invoke();
            return _inner.RenderPng(design, sizePx);
        }

        public byte[] RenderBgra(IconDesign design, int sizePx)
        {
            Rendering?.Invoke();
            return _inner.RenderBgra(design, sizePx);
        }
    }
}
