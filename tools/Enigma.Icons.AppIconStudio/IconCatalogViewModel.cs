using System;
using System.Collections.Generic;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Icons.Phosphor;

namespace Enigma.Icons.AppIconStudio;

/// <summary>The icon list: the search box, the rows it leaves, and the icon the user picked.</summary>
/// <remarks>
/// Knows nothing about the design or the preview. <see cref="MainWindowViewModel"/> listens for
/// <see cref="ActiveIcon"/> and does the rest.
/// </remarks>
public sealed class IconCatalogViewModel : ObservableObject
{
    /// <summary>
    /// The one-time catalog of all 1,512 icons. <see cref="PhosphorIconNames.All"/> is in enum order
    /// (SPEC §8.4), so the index <i>is</i> the <see cref="PhosphorIcon"/> value — no
    /// <c>Enum.Parse</c>, no reflection (SPEC §2.11).
    /// </summary>
    private static readonly IconEntry[] Catalog = BuildCatalog();

    /// <summary>Creates the catalog, unfiltered, with the default icon picked.</summary>
    public IconCatalogViewModel()
    {
        // Assigned here rather than left to Reset(): ActiveIcon is non-nullable, and the compiler's
        // definite-assignment analysis does not see through a method call.
        ActiveIcon = DefaultIconEntry;
        ApplyFilter();
    }

    /// <summary>The search term. Matching is case-insensitive substring over the icon names.</summary>
    public string SearchText
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                ApplyFilter();
            }
        }
    } = StudioDefaults.SearchText;

    /// <summary>The catalog rows currently shown, after the search filter.</summary>
    /// <remarks>
    /// Replaced wholesale, never mutated: clearing and refilling an <c>ObservableCollection</c> would
    /// raise 1,512 notifications and defeat the list's virtualization.
    /// </remarks>
    public IReadOnlyList<IconEntry> FilteredIcons
    {
        get;
        private set => SetProperty(ref field, value);
    } = [];

    /// <summary>
    /// The row highlighted in the list, or null when the filter has hidden the chosen icon.
    /// </summary>
    /// <remarks>
    /// Null is a <i>list</i> state, not a design state — see <see cref="ActiveIcon"/>.
    /// </remarks>
    public IconEntry? SelectedIcon
    {
        get;
        set
        {
            if (SetProperty(ref field, value) && value is not null)
            {
                ActiveIcon = value;
            }
        }
    }

    /// <summary>The icon the design actually uses. Never null.</summary>
    /// <remarks>
    /// Separate from <see cref="SelectedIcon"/> because a <c>ListBox</c> pushes null the moment a
    /// filter hides the selected row, and a keystroke in the search box must not empty the preview.
    /// The last icon the user actually picked stays the design's until they pick another.
    /// </remarks>
    public IconEntry ActiveIcon
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>The message shown in place of the list when the filter matches nothing.</summary>
    public string EmptyMessage
    {
        get;
        private set => SetProperty(ref field, value);
    } = string.Empty;

    /// <summary>False when the filter matched nothing; hides the list and shows <see cref="EmptyMessage"/>.</summary>
    public bool HasResults
    {
        get;
        private set => SetProperty(ref field, value);
    } = true;

    /// <summary>Picks the default icon again and clears the search, so that icon is visible.</summary>
    public void Reset()
    {
        // The icon first: ApplyFilter reads ActiveIcon to decide what the list highlights.
        ActiveIcon = DefaultIconEntry;
        SearchText = StudioDefaults.SearchText;

        // Unconditionally, because SearchText's setter only filters when the text actually changed —
        // and a reset from an already-empty search box still has to re-highlight the restored icon.
        ApplyFilter();
    }

    /// <summary>The row a new — or a freshly reset — catalog has picked.</summary>
    /// <remarks>
    /// <see cref="PhosphorIconNames.All"/> is in enum order (SPEC §8.4), so the cast <i>is</i> the
    /// index — no <c>Enum.Parse</c>, no reflection (SPEC §2.11).
    /// </remarks>
    private static IconEntry DefaultIconEntry => Catalog[(int)StudioDefaults.Icon];

    private static IconEntry[] BuildCatalog()
    {
        IReadOnlyList<string> names = PhosphorIconNames.All;
        var catalog = new IconEntry[names.Count];

        for (int i = 0; i < catalog.Length; i++)
        {
            catalog[i] = new IconEntry((PhosphorIcon)i, names[i]);
        }

        return catalog;
    }

    private void ApplyFilter()
    {
        string term = SearchText.Trim();

        List<IconEntry> matches;
        if (term.Length == 0)
        {
            matches = new List<IconEntry>(Catalog);
        }
        else
        {
            matches = [];
            foreach (IconEntry entry in Catalog)
            {
                if (entry.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(entry);
                }
            }
        }

        FilteredIcons = matches;
        HasResults = matches.Count > 0;
        EmptyMessage = string.Format(CultureInfo.InvariantCulture, "No icons match '{0}'", term);

        // Restore the highlight when the chosen icon is back in view, so clearing the search box
        // leaves the list showing what the preview is showing.
        SelectedIcon = matches.Contains(ActiveIcon) ? ActiveIcon : null;
    }
}
