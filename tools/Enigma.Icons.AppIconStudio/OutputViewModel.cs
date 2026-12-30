using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Icons.AppIconStudio.Design;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Services;

namespace Enigma.Icons.AppIconStudio;

/// <summary>The output panel: where the files go, what they are called, and which sizes are written.</summary>
/// <remarks>
/// Describes an export but does not run one. The export also needs the design, which this class does
/// not know, so <see cref="MainWindowViewModel"/> owns the command and combines the two through
/// <see cref="CreateRequest"/>.
/// </remarks>
public sealed class OutputViewModel : ObservableObject
{
    /// <summary>
    /// The frame sizes the icon list offers, all ticked by default — Windows' recommended set, and
    /// the largest an ICO directory can address is 256.
    /// </summary>
    private static readonly int[] OfferedIcoSizes = [16, 24, 32, 48, 64, 128, 256];

    /// <summary>
    /// The standalone PNG sizes the list offers. Only the three largest start ticked: those are the
    /// About/splash assets the icon itself cannot serve well, and the small ones are already inside
    /// the <c>.ico</c>.
    /// </summary>
    private static readonly int[] OfferedPngSizes = [16, 32, 64, 128, 256, 512, 1024];

    private static readonly int[] DefaultPngSizes = [256, 512, 1024];

    /// <summary>How long after the last keystroke in the folder box the disk is asked about it.</summary>
    private static readonly TimeSpan TypingDelay = TimeSpan.FromMilliseconds(250);

    private readonly IFolderPicker _folderPicker;
    private readonly IFolderProbe _folderProbe;
    private readonly TimeProvider _timeProvider;

    /// <summary>What is known about <see cref="OutputDirectory"/>.</summary>
    private FolderState _folderState = FolderState.Unknown;

    /// <summary>
    /// Cancels the check in progress, or null when none is. Owned and disposed by
    /// <see cref="CheckFolderAsync"/>; only ever touched on the UI thread.
    /// </summary>
    private CancellationTokenSource? _folderCheckCancellation;

    /// <summary>Creates the output settings at their defaults, with no folder chosen.</summary>
    /// <param name="folderPicker">Asks the user where to write the files.</param>
    /// <param name="folderProbe">Tells whether the folder exists.</param>
    /// <param name="timeProvider">Measures the pause after a keystroke.</param>
    /// <exception cref="ArgumentNullException">Any argument is null.</exception>
    public OutputViewModel(IFolderPicker folderPicker, IFolderProbe folderProbe, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(folderPicker);
        ArgumentNullException.ThrowIfNull(folderProbe);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _folderPicker = folderPicker;
        _folderProbe = folderProbe;
        _timeProvider = timeProvider;

        IcoSizes = BuildSizeOptions(OfferedIcoSizes, OfferedIcoSizes);
        PngSizes = BuildSizeOptions(OfferedPngSizes, DefaultPngSizes);

        BrowseCommand = new AsyncRelayCommand(OnBrowseAsync);

        RefreshBlocker();
        RefreshCaption();
    }

    /// <summary>What the last folder check found out.</summary>
    private enum FolderState
    {
        /// <summary>Not checked since the path last changed.</summary>
        Unknown,

        /// <summary>The folder exists.</summary>
        Found,

        /// <summary>The folder does not exist, or cannot be reached.</summary>
        Missing,
    }

    /// <summary>The directory the next export writes into. Must exist before an export can run.</summary>
    /// <remarks>
    /// A change does not touch the disk. It marks the folder as unchecked and schedules one check for
    /// when the typing pauses, so an unreachable network share cannot freeze the window per keystroke.
    /// </remarks>
    public string OutputDirectory
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                _folderState = FolderState.Unknown;
                StartFolderCheck(TypingDelay);
                RefreshBlocker();
            }
        }
    } = string.Empty;

    /// <summary>The folder check in progress, or a completed task. Awaited by the tests.</summary>
    public Task FolderCheck { get; private set; } = Task.CompletedTask;

    /// <summary>The file-name stem: <c>app</c> writes <c>app.ico</c> and <c>app-256.png</c>.</summary>
    public string BaseName
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                RefreshBlocker();
                RefreshCaption();
            }
        }
    } = StudioDefaults.BaseName;

    /// <summary>The frame sizes offered for the <c>.ico</c>.</summary>
    public IReadOnlyList<SizeOption> IcoSizes { get; }

    /// <summary>The sizes offered for the standalone PNGs.</summary>
    public IReadOnlyList<SizeOption> PngSizes { get; }

    /// <summary>Why these settings cannot be exported yet, or null when they can.</summary>
    /// <remarks>
    /// The base-name rule is <see cref="ExportRequest.IsValidBaseName"/> — the same predicate the
    /// request constructor enforces, so the button and the constructor can never disagree, and
    /// neither has to learn the answer by catching an exception per keystroke.
    /// </remarks>
    public string? Blocker
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>The files the next export writes, for the line beside the base name.</summary>
    public string OutputCaption
    {
        get;
        private set => SetProperty(ref field, value);
    } = string.Empty;

    /// <summary>Asks for an output directory.</summary>
    public AsyncRelayCommand BrowseCommand { get; }

    /// <summary>Combines a design with these settings.</summary>
    /// <param name="design">The design to export.</param>
    /// <returns>The validated, normalized request.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="design"/> is null.</exception>
    /// <exception cref="ArgumentException">The output directory, base name or size selection is not
    /// usable — the same rules <see cref="Blocker"/> describes.</exception>
    public ExportRequest CreateRequest(IconDesign design)
        => new ExportRequest(
            design,
            OutputDirectory.Trim(),
            BaseName,
            SelectedSizes(IcoSizes),
            SelectedSizes(PngSizes));

    /// <summary>Restores the base name and both size lists. <see cref="OutputDirectory"/> is kept.</summary>
    /// <remarks>
    /// The folder is a session destination rather than a design value: clearing it would disable the
    /// export and send the user back through the file dialog, which costs more than the reset saves.
    /// </remarks>
    public void Reset()
    {
        BaseName = StudioDefaults.BaseName;
        RestoreDefaultSizes(IcoSizes);
        RestoreDefaultSizes(PngSizes);
    }

    /// <summary>Asks again whether the folder exists, keeping the current answer until the new one arrives.</summary>
    /// <remarks>
    /// For the moments when the folder may have changed without its path changing: the user returns from
    /// a file manager, or an export has just failed.
    /// </remarks>
    public void RecheckFolder() => StartFolderCheck(TimeSpan.Zero);

    private void StartFolderCheck(TimeSpan delay)
    {
        // Whatever is still running is about an older question. Cancelling it also makes sure that a
        // slow answer can never overwrite a newer one.
        _folderCheckCancellation?.Cancel();
        _folderCheckCancellation = null;

        string directory = OutputDirectory.Trim();
        FolderCheck = directory.Length == 0 ? Task.CompletedTask : CheckFolderAsync(directory, delay);
    }

    private async Task CheckFolderAsync(string directory, TimeSpan delay)
    {
        using var cancellation = new CancellationTokenSource();
        _folderCheckCancellation = cancellation;

        try
        {
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, _timeProvider, cancellation.Token);
            }

            bool exists = await _folderProbe.ExistsAsync(directory, cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();

            _folderState = exists ? FolderState.Found : FolderState.Missing;
            RefreshBlocker();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Superseded by a newer check, which reports instead.
        }
        finally
        {
            // Only our own: a newer check may already have put its source here.
            if (ReferenceEquals(_folderCheckCancellation, cancellation))
            {
                _folderCheckCancellation = null;
            }
        }
    }

    private void RefreshBlocker() => Blocker = DescribeBlocker();

    private string? DescribeBlocker()
    {
        if (string.IsNullOrWhiteSpace(OutputDirectory))
        {
            return "Choose an output folder.";
        }

        if (_folderState == FolderState.Unknown)
        {
            return "Checking the folder…";
        }

        if (_folderState == FolderState.Missing)
        {
            return "That folder does not exist.";
        }

        if (!ExportRequest.IsValidBaseName(BaseName.Trim()))
        {
            return "The base name must be a plain file name.";
        }

        if (!HasAnySize(IcoSizes) && !HasAnySize(PngSizes))
        {
            return "Select at least one size.";
        }

        return null;
    }

    private void RefreshCaption() => OutputCaption = DescribeOutput();

    private string DescribeOutput()
    {
        string baseName = BaseName.Trim();
        if (!ExportRequest.IsValidBaseName(baseName))
        {
            return "Not a usable file name.";
        }

        int[] pngSizes = SelectedSizes(PngSizes);
        var files = new List<string>(3);

        if (HasAnySize(IcoSizes))
        {
            files.Add(ExportFileName.Ico(baseName));
        }

        if (pngSizes.Length > 0)
        {
            files.Add(ExportFileName.Png(baseName, pngSizes[0]));
        }

        if (pngSizes.Length > 1)
        {
            int more = pngSizes.Length - 1;
            files.Add(string.Format(CultureInfo.InvariantCulture, "{0} more PNG file{1}", more, more == 1 ? string.Empty : "s"));
        }

        return files.Count switch
        {
            0 => "Nothing selected.",
            1 => "writes " + files[0],
            _ => "writes " + string.Join(", ", files.GetRange(0, files.Count - 1)) + " and " + files[^1],
        };
    }

    private async Task OnBrowseAsync(CancellationToken cancellationToken)
    {
        string? start = string.IsNullOrWhiteSpace(OutputDirectory) ? null : OutputDirectory.Trim();
        string? chosen = await _folderPicker.PickFolderAsync(start, cancellationToken);

        // Null is a cancelled dialog, an unavailable picker, or a folder with no local path. In every
        // case the right answer is to leave what the user already had.
        if (chosen is not null)
        {
            OutputDirectory = chosen;

            // One deliberate choice, not a keystroke: no reason to wait before checking it.
            RecheckFolder();
        }
    }

    private SizeOption[] BuildSizeOptions(int[] offered, int[] selected)
    {
        var options = new SizeOption[offered.Length];

        for (int i = 0; i < offered.Length; i++)
        {
            options[i] = new SizeOption(offered[i], Array.IndexOf(selected, offered[i]) >= 0);

            // The blocker and the caption depend on which boxes are ticked, and a CheckBox reports
            // that to its own item, not to this ViewModel.
            options[i].PropertyChanged += OnSizeOptionChanged;
        }

        return options;
    }

    private void OnSizeOptionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(SizeOption.IsSelected))
        {
            RefreshBlocker();
            RefreshCaption();
        }
    }

    /// <summary>Re-ticks a size list exactly as the window opened it.</summary>
    /// <param name="options">The list to restore.</param>
    /// <remarks>
    /// Each option knows its own starting state, so this never has to learn which sizes
    /// <see cref="BuildSizeOptions"/> was handed. Every change routes back through
    /// <see cref="OnSizeOptionChanged"/>, so <see cref="Blocker"/> re-evaluates on its own.
    /// </remarks>
    private static void RestoreDefaultSizes(IReadOnlyList<SizeOption> options)
    {
        for (int i = 0; i < options.Count; i++)
        {
            options[i].IsSelected = options[i].IsSelectedByDefault;
        }
    }

    private static bool HasAnySize(IReadOnlyList<SizeOption> options)
    {
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].IsSelected)
            {
                return true;
            }
        }

        return false;
    }

    private static int[] SelectedSizes(IReadOnlyList<SizeOption> options)
    {
        var selected = new List<int>(options.Count);

        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].IsSelected)
            {
                selected.Add(options[i].SizePx);
            }
        }

        return selected.ToArray();
    }
}
