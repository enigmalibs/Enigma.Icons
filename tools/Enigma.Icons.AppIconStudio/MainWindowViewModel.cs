using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Icons.AppIconStudio.Design;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.Phosphor;
using Microsoft.Extensions.Logging;

namespace Enigma.Icons.AppIconStudio;

/// <summary>
/// Drives the studio window: the design controls, the live preview, and the export. The icon list and
/// the output settings have ViewModels of their own, <see cref="Catalog"/> and <see cref="Output"/>.
/// </summary>
/// <remarks>
/// <para>
/// Explicit CommunityToolkit.Mvvm style — <c>field</c>-backed properties with <c>SetProperty</c> and
/// get-only command properties initialized in the constructor. No <c>[ObservableProperty]</c> /
/// <c>[RelayCommand]</c> source generators, so the class is not <c>partial</c>. The house convention
/// the gallery already follows; see <c>docs/done/FEATURE-469B.md</c>.
/// </para>
/// <para>
/// <b>The preview is the export.</b> Every image on screen comes from the same
/// <see cref="IIconRasterizer"/>, at the size it will be written, through the same
/// <see cref="IconDesign"/> instance the exporter will receive. There is no second composition path
/// that could quietly disagree with the files on disk.
/// </para>
/// </remarks>
public sealed class MainWindowViewModel : ObservableObject
{
    /// <summary>The edge of the large preview, in pixels.</summary>
    public const int PreviewSizePx = 256;

    /// <summary>How long after the last change the preview is re-rendered.</summary>
    private static readonly TimeSpan PreviewDelay = TimeSpan.FromMilliseconds(150);

    /// <summary>
    /// The small sizes shown beside the main preview, largest first — where a too-generous glyph
    /// scale stops being legible.
    /// </summary>
    private static readonly int[] ThumbnailSizes = [64, 48, 32, 16];

    private readonly IIconRasterizer _rasterizer;
    private readonly IconExporter _exporter;
    private readonly ILogger<MainWindowViewModel> _logger;

    /// <summary>Coalesces slider drags and keystrokes into one re-render.</summary>
    private readonly DispatcherTimer _previewDebounce;

    /// <summary>Creates the ViewModel and renders the initial preview.</summary>
    /// <param name="rasterizer">Turns the current design into the images on screen.</param>
    /// <param name="exporter">Writes the icon and PNG files.</param>
    /// <param name="catalog">The icon list.</param>
    /// <param name="output">The output settings.</param>
    /// <param name="logger">Keeps the exception behind a failed preview or export.</param>
    /// <exception cref="ArgumentNullException">Any argument is null.</exception>
    public MainWindowViewModel(
        IIconRasterizer rasterizer,
        IconExporter exporter,
        IconCatalogViewModel catalog,
        OutputViewModel output,
        ILogger<MainWindowViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(rasterizer);
        ArgumentNullException.ThrowIfNull(exporter);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(logger);

        _rasterizer = rasterizer;
        _exporter = exporter;
        _logger = logger;
        Catalog = catalog;
        Output = output;

        _previewDebounce = new DispatcherTimer { Interval = PreviewDelay };
        _previewDebounce.Tick += OnPreviewDebounceTick;

        GenerateCommand = new AsyncRelayCommand(OnGenerateAsync, CanGenerate);
        CancelGenerateCommand = new RelayCommand(OnCancelGenerate, () => IsExporting);
        ResetCommand = new RelayCommand(Reset);

        // Never unsubscribed: all three objects live exactly as long as the window.
        Catalog.PropertyChanged += OnCatalogPropertyChanged;
        Output.PropertyChanged += OnOutputPropertyChanged;

        // Assigned here as well as in RegeneratePreview(): CurrentDesign is non-nullable, and the
        // compiler's definite-assignment analysis does not see through a method call.
        CurrentDesign = BuildDesign();

        RegeneratePreview();
        RefreshGenerateState();
    }

    /// <summary>The icon list and its search box.</summary>
    public IconCatalogViewModel Catalog { get; }

    /// <summary>The output folder, base name and sizes.</summary>
    public OutputViewModel Output { get; }

    /// <summary>The weight the glyph is drawn in.</summary>
    public WeightOption SelectedWeight
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = FindWeight(StudioDefaults.Weight);

    /// <summary>Flat colour or two-stop gradient.</summary>
    public FillModeOption SelectedFillMode
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(IsGradient));
                SchedulePreview();
            }
        }
    } = FindFillMode(StudioDefaults.FillMode);

    /// <summary>True when the plate is a gradient; enables the second colour and the angle slider.</summary>
    public bool IsGradient => SelectedFillMode.Mode == PlateFillMode.LinearGradient;

    /// <summary>The flat plate colour, or gradient stop 0.</summary>
    public Color PrimaryColor
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.PrimaryColor;

    /// <summary>Gradient stop 1. Ignored while the plate is solid.</summary>
    public Color SecondaryColor
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.SecondaryColor;

    /// <summary>The gradient direction in degrees, clockwise from left-to-right.</summary>
    public double GradientAngle
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.GradientAngleDegrees;

    /// <summary>The colour every glyph layer paints with.</summary>
    public Color GlyphColor
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.GlyphColor;

    /// <summary>Corner radius as a fraction of the plate edge, 0.0–0.5.</summary>
    public double CornerRadiusRatio
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.CornerRadiusRatio;

    /// <summary>The fraction of the plate edge the glyph spans, 0.2–1.0.</summary>
    public double GlyphScale
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SchedulePreview();
            }
        }
    } = StudioDefaults.GlyphScale;

    /// <summary>The design the preview last rendered, and the one an export will use. Never null.</summary>
    public IconDesign CurrentDesign
    {
        get;
        private set => SetProperty(ref field, value);
        // Assigned in the constructor, before the object escapes, so no binding can ever read a null
        // here. Not null-forgiven with `= null!`: the constructor's own assignment is what the
        // compiler is being shown, and a real value costs nothing.
    }

    /// <summary>The 256 px preview, or null when the last render failed.</summary>
    public Bitmap? PreviewImage
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>The small-size strip beside the main preview.</summary>
    public IReadOnlyList<IconThumbnail> Thumbnails
    {
        get;
        private set => SetProperty(ref field, value);
    } = [];

    /// <summary>The status line at the bottom of the window.</summary>
    public string StatusText
    {
        get;
        private set => SetProperty(ref field, value);
    } = string.Empty;

    /// <summary>The six weights, with their display names.</summary>
    public IReadOnlyList<WeightOption> Weights => WeightOptionList;

    /// <summary>The two plate fill modes, with their display names.</summary>
    public IReadOnlyList<FillModeOption> FillModes => FillModeOptionList;

    /// <summary>True while an export is running; the button stays disabled until it finishes.</summary>
    public bool IsExporting
    {
        get;
        private set
        {
            if (SetProperty(ref field, value))
            {
                RefreshGenerateState();
            }
        }
    }

    /// <summary>Why Generate is disabled, or empty when it is ready.</summary>
    /// <remarks>
    /// A disabled button with no explanation is a guessing game — especially the "pick a folder
    /// first" case, which is where every run starts.
    /// </remarks>
    public string GenerateHint
    {
        get;
        private set => SetProperty(ref field, value);
    } = string.Empty;

    /// <summary>Writes the icon and the PNGs.</summary>
    public AsyncRelayCommand GenerateCommand { get; }

    /// <summary>Stops the running export. Files it has already written stay.</summary>
    public RelayCommand CancelGenerateCommand { get; }

    /// <summary>Puts every design and output setting back to the value the window opened with.</summary>
    /// <remarks>
    /// Always enabled. Tracking whether the window is already at its defaults would mean comparing
    /// eleven values on every property change, and "why is Reset greyed out?" is a worse question
    /// than a click that does nothing.
    /// </remarks>
    public RelayCommand ResetCommand { get; }

    /// <summary>Builds the request the next export would run.</summary>
    /// <remarks>
    /// Composed from the <i>current</i> control values rather than from <see cref="CurrentDesign"/>:
    /// the preview is debounced, so pressing Generate within 150 ms of moving a slider would
    /// otherwise write the design as it was before the move.
    /// </remarks>
    /// <returns>The validated, normalized request.</returns>
    /// <exception cref="ArgumentException">The output directory, base name or size selection is not
    /// usable — the same rules <see cref="OutputViewModel.Blocker"/> describes.</exception>
    public ExportRequest BuildExportRequest()
        => Output.CreateRequest(BuildDesign());

    /// <summary>
    /// Restores every design and output setting to its <see cref="StudioDefaults"/> value, and
    /// re-renders immediately.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The output folder is deliberately kept</b> — see <see cref="OutputViewModel.Reset"/>. The
    /// button's tooltip says so, so the exception is not a surprise.
    /// </para>
    /// <para>
    /// The render is synchronous rather than debounced. <see cref="SchedulePreview"/> exists to
    /// coalesce slider drags and keystrokes; a reset is one deliberate click, so the preview, the
    /// thumbnail strip and <see cref="StatusText"/> are correct the instant the button is released —
    /// the same closing move the constructor makes.
    /// </para>
    /// </remarks>
    public void Reset()
    {
        Catalog.Reset();

        SelectedWeight = FindWeight(StudioDefaults.Weight);
        SelectedFillMode = FindFillMode(StudioDefaults.FillMode);
        PrimaryColor = StudioDefaults.PrimaryColor;
        SecondaryColor = StudioDefaults.SecondaryColor;
        GradientAngle = StudioDefaults.GradientAngleDegrees;
        GlyphColor = StudioDefaults.GlyphColor;
        CornerRadiusRatio = StudioDefaults.CornerRadiusRatio;
        GlyphScale = StudioDefaults.GlyphScale;

        Output.Reset();

        _previewDebounce.Stop();
        RegeneratePreview();
    }

    /// <summary>
    /// Backs <see cref="Weights"/>. A static property rather than an instance one because
    /// <see cref="SelectedWeight"/>'s initializer reads it, and instance initializers cannot see
    /// instance members.
    /// </summary>
    private static IReadOnlyList<WeightOption> WeightOptionList { get; } =
    [
        new WeightOption("Thin", PhosphorWeight.Thin),
        new WeightOption("Light", PhosphorWeight.Light),
        new WeightOption("Regular", PhosphorWeight.Regular),
        new WeightOption("Bold", PhosphorWeight.Bold),

        // Index 4, and the default: a solid glyph is what reads at 16 px, which is the size an app
        // icon is judged at most often.
        new WeightOption("Fill", PhosphorWeight.Fill),
        new WeightOption("Duotone", PhosphorWeight.Duotone),
    ];

    /// <summary>Backs <see cref="FillModes"/>; static for the same reason as <see cref="WeightOptionList"/>.</summary>
    private static IReadOnlyList<FillModeOption> FillModeOptionList { get; } =
    [
        new FillModeOption("Solid", PlateFillMode.Solid),
        new FillModeOption("Gradient", PlateFillMode.LinearGradient),
    ];

    /// <summary>Finds the selector entry for a weight.</summary>
    /// <param name="weight">The weight to look up.</param>
    /// <returns>The matching <see cref="WeightOption"/>.</returns>
    /// <exception cref="InvalidOperationException">No entry carries that weight.</exception>
    /// <remarks>
    /// A lookup rather than <c>WeightOptionList[4]</c>: the default is stated once, as a weight, in
    /// <see cref="StudioDefaults"/> — reordering the selector must not silently change it. Six
    /// comparisons, run on construction and on a reset, never on the render path.
    /// </remarks>
    private static WeightOption FindWeight(PhosphorWeight weight)
    {
        foreach (WeightOption option in WeightOptionList)
        {
            if (option.Weight == weight)
            {
                return option;
            }
        }

        // Unreachable while the list covers all six declared weights. A throw rather than a silent
        // fallback to the first entry, so an edit that drops one fails loudly instead of quietly
        // changing what the studio opens with.
        throw new InvalidOperationException("No weight option matches the requested weight.");
    }

    /// <summary>Finds the selector entry for a plate fill mode.</summary>
    /// <param name="mode">The mode to look up.</param>
    /// <returns>The matching <see cref="FillModeOption"/>.</returns>
    /// <exception cref="InvalidOperationException">No entry carries that mode.</exception>
    private static FillModeOption FindFillMode(PlateFillMode mode)
    {
        foreach (FillModeOption option in FillModeOptionList)
        {
            if (option.Mode == mode)
            {
                return option;
            }
        }

        throw new InvalidOperationException("No fill mode option matches the requested mode.");
    }

    /// <summary>Rebuilds <see cref="CurrentDesign"/> from the current control state.</summary>
    /// <returns>The design the preview and any export will use.</returns>
    private IconDesign BuildDesign()
    {
        PlateFill plate = SelectedFillMode.Mode == PlateFillMode.Solid
            ? PlateFill.Solid(PrimaryColor)
            : PlateFill.LinearGradient(PrimaryColor, SecondaryColor, GradientAngle);

        return new IconDesign(
            Catalog.ActiveIcon.Kind,
            SelectedWeight.Weight,
            GlyphColor,
            plate,
            CornerRadiusRatio,
            GlyphScale);
    }

    /// <summary>Queues a preview re-render, restarting the debounce window.</summary>
    /// <remarks>
    /// Restart, do not extend: one render, <see cref="PreviewDelay"/> after the last change, so
    /// dragging a slider costs one render rather than one per pixel.
    /// </remarks>
    private void SchedulePreview()
    {
        _previewDebounce.Stop();
        _previewDebounce.Start();
    }

    /// <summary>Renders the current design into the preview and the thumbnail strip.</summary>
    private void RegeneratePreview()
    {
        try
        {
            IconDesign design = BuildDesign();
            CurrentDesign = design;

            PreviewImage = Decode(_rasterizer.RenderPng(design, PreviewSizePx));

            var thumbnails = new List<IconThumbnail>(ThumbnailSizes.Length);
            foreach (int size in ThumbnailSizes)
            {
                thumbnails.Add(new IconThumbnail(size, Decode(_rasterizer.RenderPng(design, size))));
            }

            Thumbnails = thumbnails;
            StatusText = DescribeDesign();
        }
        catch (Exception exception)
        {
            // Deliberately broad, for the same reason Icon.Render swallows everything (SPEC §10.2,
            // §15): this runs off a dispatcher tick, and an escaping exception takes the window down
            // rather than the one image that failed. The failure is reported, not hidden.
            _logger.LogError(exception, "The preview of {Icon} could not be rendered", Catalog.ActiveIcon.Name);
            PreviewImage = null;
            Thumbnails = [];
            StatusText = string.Format(
                CultureInfo.InvariantCulture,
                "Preview failed: {0}",
                exception.Message);
        }
    }

    private bool CanGenerate() => !IsExporting && Output.Blocker is null;

    private void RefreshGenerateState()
    {
        GenerateHint = IsExporting ? "Writing…" : Output.Blocker ?? string.Empty;
        GenerateCommand.NotifyCanExecuteChanged();
        CancelGenerateCommand.NotifyCanExecuteChanged();
    }

    private void OnCatalogPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(IconCatalogViewModel.ActiveIcon))
        {
            SchedulePreview();
        }
    }

    private void OnOutputPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(OutputViewModel.Blocker))
        {
            RefreshGenerateState();
        }
    }

    private void OnCancelGenerate() => GenerateCommand.Cancel();

    private async Task OnGenerateAsync(CancellationToken cancellationToken)
    {
        IsExporting = true;
        try
        {
            ExportResult result = await _exporter.ExportAsync(BuildExportRequest(), cancellationToken);

            StatusText = string.Format(
                CultureInfo.InvariantCulture,
                "Wrote {0} file{1} to {2}",
                result.WrittenFiles.Count,
                result.WrittenFiles.Count == 1 ? string.Empty : "s",
                result.OutputDirectory);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            StatusText = "Export cancelled.";
        }
        catch (Exception exception)
        {
            // Deliberately broad. An export touches the file system and a rendering backend, and this
            // runs inside a command whose task nobody awaits — an escaping exception would be an
            // unobserved crash rather than a message. The failure is reported, not hidden.
            _logger.LogError(exception, "The export of {Icon} failed", Catalog.ActiveIcon.Name);
            StatusText = string.Format(
                CultureInfo.InvariantCulture,
                "Export failed: {0}",
                exception.Message);

            // The likeliest reason is that the folder is gone. Asking again lets the hint say so.
            Output.RecheckFolder();
        }
        finally
        {
            IsExporting = false;
        }
    }

    /// <summary>
    /// Decodes a rendered PNG into a bitmap the UI can show.
    /// </summary>
    /// <remarks>
    /// <b>The result is never disposed.</b> An <c>Image</c> keeps the <c>Bitmap</c> it was handed and
    /// draws it on the render thread, so disposing the previous one when a new render arrives is a
    /// race with a native surface, not a tidy-up. They are left to the garbage collector, and the
    /// 150 ms debounce is what keeps the churn bounded — a 256 px preview plus four thumbnails is
    /// about 340 KB per render.
    /// </remarks>
    private static Bitmap Decode(byte[] png)
    {
        using var stream = new MemoryStream(png, writable: false);

        return new Bitmap(stream);
    }

    private void OnPreviewDebounceTick(object? sender, EventArgs e)
    {
        // One shot: stop before rendering, so a tick never repeats.
        _previewDebounce.Stop();
        RegeneratePreview();
    }

    private string DescribeDesign()
        => string.Format(
            CultureInfo.InvariantCulture,
            "{0} · {1} · {2} plate · {3:0}% corner · {4:0}% glyph",
            Catalog.ActiveIcon.Name,
            SelectedWeight.Name,
            SelectedFillMode.Name,
            CornerRadiusRatio * 100,
            GlyphScale * 100);
}
