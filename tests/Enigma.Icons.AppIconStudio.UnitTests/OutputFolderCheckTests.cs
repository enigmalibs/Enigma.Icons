using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Enigma.Icons.AppIconStudio.Services;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>
/// When the output panel asks the disk about its folder: once the typing pauses, never per keystroke,
/// and never for a change that has nothing to do with the folder.
/// </summary>
/// <remarks>
/// <c>[AvaloniaFact]</c> for the dispatcher: the ViewModel relies on its continuations coming back to
/// the UI thread.
/// </remarks>
public sealed class OutputFolderCheckTests
{
    private static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(250);

    private readonly FakeFolderPicker _picker = new();
    private readonly FakeFolderProbe _probe = new();
    private readonly ManualTimeProvider _time = new();

    [AvaloniaFact]
    public async Task ABurstOfKeystrokes_AsksOnceAboutTheFinalPath()
    {
        OutputViewModel output = Create();

        foreach (string typed in new[] { "/s", "/sh", "/sha", "/share" })
        {
            output.OutputDirectory = typed;
            _time.Advance(Pause / 2);
        }

        Assert.Empty(_probe.Asked);
        Assert.Equal("Checking the folder…", output.Blocker);

        _time.Advance(Pause);
        await output.FolderCheck;

        Assert.Equal(["/share"], _probe.Asked);
        Assert.Null(output.Blocker);
    }

    [AvaloniaFact]
    public async Task ABaseNameOrSizeChange_DoesNotAsk()
    {
        OutputViewModel output = await CreateWithFolderAsync("/out");
        _probe.Asked.Clear();

        output.BaseName = "other";
        output.IcoSizes[0].IsSelected = false;
        output.Reset();
        _time.Advance(Pause);

        Assert.Empty(_probe.Asked);
        Assert.Null(output.Blocker);
    }

    [AvaloniaFact]
    public async Task ALateAnswerAboutAnOlderPath_IsIgnored()
    {
        var slow = new TaskCompletionSource<bool>();
        _probe.Answer = path => path == "/slow" ? slow.Task : Task.FromResult(false);
        OutputViewModel output = Create();

        output.OutputDirectory = "/slow";
        _time.Advance(Pause);
        Task older = output.FolderCheck;

        output.OutputDirectory = "/missing";
        _time.Advance(Pause);
        await output.FolderCheck;

        slow.SetResult(true);
        await older;

        Assert.Equal("That folder does not exist.", output.Blocker);
    }

    [AvaloniaFact]
    public async Task AFolderFromTheDialog_IsCheckedWithoutWaiting()
    {
        _picker.Result = "/chosen";
        OutputViewModel output = Create();

        await output.BrowseCommand.ExecuteAsync(null);
        await output.FolderCheck;

        Assert.Equal(["/chosen"], _probe.Asked);
        Assert.Null(output.Blocker);
    }

    [AvaloniaFact]
    public async Task ABlankFolder_IsNeverAskedAbout()
    {
        OutputViewModel output = await CreateWithFolderAsync("/out");
        _probe.Asked.Clear();

        output.OutputDirectory = "   ";
        _time.Advance(Pause);
        output.RecheckFolder();
        await output.FolderCheck;

        Assert.Empty(_probe.Asked);
        Assert.Equal("Choose an output folder.", output.Blocker);
    }

    [AvaloniaFact]
    public async Task RecheckFolder_NoticesAFolderCreatedMeanwhile_WithoutFlickering()
    {
        _probe.Answer = _ => Task.FromResult(false);
        OutputViewModel output = await CreateWithFolderAsync("/new");
        Assert.Equal("That folder does not exist.", output.Blocker);

        var blockers = new List<string?>();
        output.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(OutputViewModel.Blocker))
            {
                blockers.Add(output.Blocker);
            }
        };

        _probe.Answer = _ => Task.FromResult(true);
        output.RecheckFolder();
        await output.FolderCheck;

        // Straight from "missing" to "ready": no "Checking…" in between.
        Assert.Equal([null], blockers);
    }

    [AvaloniaFact]
    public async Task AProbeThatBreaksItsContract_DoesNotBreakTheNextCheck()
    {
        _probe.Answer = _ => Task.FromException<bool>(new InvalidOperationException("broken"));
        OutputViewModel output = Create();
        output.OutputDirectory = "/a";
        _time.Advance(Pause);
        await Assert.ThrowsAsync<InvalidOperationException>(() => output.FolderCheck);

        _probe.Answer = _ => Task.FromResult(true);
        output.OutputDirectory = "/b";
        _time.Advance(Pause);
        await output.FolderCheck;

        Assert.Null(output.Blocker);
    }

    [Fact]
    public async Task FolderProbe_AnswersFromTheDisk()
    {
        using var temp = new TempDirectory();
        var probe = new FolderProbe();

        Assert.True(await probe.ExistsAsync(temp.Path, TestContext.Current.CancellationToken));
        Assert.False(await probe.ExistsAsync(temp.Path + "-missing", TestContext.Current.CancellationToken));
        Assert.False(await probe.ExistsAsync("\0", TestContext.Current.CancellationToken));
    }

    private OutputViewModel Create() => new(_picker, _probe, _time);

    private async Task<OutputViewModel> CreateWithFolderAsync(string path)
    {
        OutputViewModel output = Create();
        output.OutputDirectory = path;
        _time.Advance(Pause);
        await output.FolderCheck;

        return output;
    }
}
