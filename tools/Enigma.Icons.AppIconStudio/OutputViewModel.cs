using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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

    private readonly IFolderPicker _folderPicker;

    /// <summary>Creates the output settings at their defaults, with no folder chosen.</summary>
    /// <param name="folderPicker">Asks the user where to write the files.</param>
    /// <exception cref="ArgumentNullException"><paramref name="folderPicker"/> is null.</exception>
    public OutputViewModel(IFolderPicker folderPicker)
    {
        ArgumentNullException.ThrowIfNull(folderPicker);
        _folderPicker = folderPicker;

        IcoSizes = BuildSizeOptions(OfferedIcoSizes, OfferedIcoSizes);
        PngSizes = BuildSizeOptions(OfferedPngSizes, DefaultPngSizes);

        BrowseCommand = new AsyncRelayCommand(OnBrowseAsync);

        RefreshBlocker();
    }

    /// <summary>The directory the next export writes into. Must exist before an export can run.</summary>
    public string OutputDirectory
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                RefreshBlocker();
            }
        }
    } = string.Empty;

    /// <summary>The file-name stem: <c>app</c> writes <c>app.ico</c> and <c>app-256.png</c>.</summary>
    public string BaseName
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                RefreshBlocker();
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

    private void RefreshBlocker() => Blocker = DescribeBlocker();

    private string? DescribeBlocker()
    {
        string directory = OutputDirectory.Trim();
        if (directory.Length == 0)
        {
            return "Choose an output folder.";
        }

        if (!Directory.Exists(directory))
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

    private async Task OnBrowseAsync()
    {
        string? start = string.IsNullOrWhiteSpace(OutputDirectory) ? null : OutputDirectory.Trim();
        string? chosen = await _folderPicker.PickFolderAsync(start).ConfigureAwait(true);

        // Null is a cancelled dialog, an unavailable picker, or a folder with no local path. In every
        // case the right answer is to leave what the user already had.
        if (chosen is not null)
        {
            OutputDirectory = chosen;
        }
    }

    private SizeOption[] BuildSizeOptions(int[] offered, int[] selected)
    {
        var options = new SizeOption[offered.Length];

        for (int i = 0; i < offered.Length; i++)
        {
            options[i] = new SizeOption(offered[i], Array.IndexOf(selected, offered[i]) >= 0);

            // The blocker depends on at least one box being ticked, and a CheckBox reports that to
            // its own item, not to this ViewModel.
            options[i].PropertyChanged += OnSizeOptionChanged;
        }

        return options;
    }

    private void OnSizeOptionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(SizeOption.IsSelected))
        {
            RefreshBlocker();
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
