using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>
/// The status line shows a failure's message only. The exception itself, with its stack trace, has to
/// reach the log.
/// </summary>
public sealed class FailureLoggingTests
{
    private readonly RecordingLogger<MainWindowViewModel> _logger = new();

    [AvaloniaFact]
    public void AFailedPreview_IsLoggedOnceWithItsException()
    {
        // The fake's PNG is a bare signature, so decoding it fails.
        MainWindowViewModel vm = TestStudio.Create(rasterizer: new FakeRasterizer(), logger: _logger);

        Assert.StartsWith("Preview failed:", vm.StatusText, StringComparison.Ordinal);
        (LogLevel level, Exception? exception, string message) = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Error, level);
        Assert.NotNull(exception);
        Assert.Equal("The preview of markdown-logo could not be rendered", message);
    }

    [AvaloniaFact]
    public async Task AFailedExport_IsLoggedOnceWithItsException_AndWithoutTheFolder()
    {
        MainWindowViewModel vm = TestStudio.Create(logger: _logger);
        using var temp = new TempDirectory();
        await vm.Output.ChooseFolderAsync(temp.Path);
        Directory.Delete(temp.Path, recursive: true);

        await vm.GenerateCommand.ExecuteAsync(null);

        Assert.StartsWith("Export failed:", vm.StatusText, StringComparison.Ordinal);
        (LogLevel level, Exception? exception, string message) = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Error, level);
        Assert.IsType<DirectoryNotFoundException>(exception);
        Assert.Equal("The export of markdown-logo failed", message);
    }

    [AvaloniaFact]
    public async Task ASuccessfulExport_LogsNothing()
    {
        MainWindowViewModel vm = TestStudio.Create(logger: _logger);
        using var temp = new TempDirectory();
        await vm.Output.ChooseFolderAsync(temp.Path);

        await vm.GenerateCommand.ExecuteAsync(null);

        Assert.StartsWith("Wrote ", vm.StatusText, StringComparison.Ordinal);
        Assert.Empty(_logger.Entries);
    }
}
