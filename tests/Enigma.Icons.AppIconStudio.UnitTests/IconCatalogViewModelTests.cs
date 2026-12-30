using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Icons.Phosphor;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>The icon list on its own: filtering, highlighting, and which icon counts as picked.</summary>
/// <remarks>Plain <c>[Fact]</c>s: nothing here needs a dispatcher or a render backend.</remarks>
public sealed class IconCatalogViewModelTests
{
    [Fact]
    public void Constructor_ListsEverythingAndPicksTheDefaultIcon()
    {
        var catalog = new IconCatalogViewModel();

        Assert.Equal(PhosphorIconNames.All.Count, catalog.FilteredIcons.Count);
        Assert.Equal(StudioDefaults.Icon, catalog.ActiveIcon.Kind);
        Assert.Same(catalog.ActiveIcon, catalog.SelectedIcon);
    }

    [Fact]
    public void SearchText_FiltersTheCatalogCaseInsensitively()
    {
        var catalog = new IconCatalogViewModel();

        catalog.SearchText = "MARKDOWN";

        // NotEmpty first: Assert.All passes vacuously on an empty sequence, and this solution is on
        // xunit.v3 3.2.2, which has no `throwIfEmpty` overload yet.
        Assert.NotEmpty(catalog.FilteredIcons);
        Assert.All(
            catalog.FilteredIcons,
            entry => Assert.Contains("markdown", entry.Name, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SearchText_ReportsAnEmptyResult()
    {
        var catalog = new IconCatalogViewModel();

        catalog.SearchText = "no-such-icon-anywhere";

        Assert.Empty(catalog.FilteredIcons);
        Assert.False(catalog.HasResults);
        Assert.Contains("no-such-icon-anywhere", catalog.EmptyMessage, StringComparison.Ordinal);
    }

    [Fact]
    public void AFilterThatHidesTheChosenIconDoesNotChangeTheDesign()
    {
        var catalog = new IconCatalogViewModel();
        IconEntry chosen = catalog.ActiveIcon;

        catalog.SearchText = "acorn";

        // The list has no row to highlight, but the design keeps the icon the user picked.
        Assert.Null(catalog.SelectedIcon);
        Assert.Same(chosen, catalog.ActiveIcon);
    }

    [Fact]
    public void ClearingTheSearchRestoresTheHighlight()
    {
        var catalog = new IconCatalogViewModel();
        IconEntry chosen = catalog.ActiveIcon;

        catalog.SearchText = "acorn";
        catalog.SearchText = string.Empty;

        Assert.Same(chosen, catalog.SelectedIcon);
        Assert.Same(chosen, catalog.ActiveIcon);
    }

    [Fact]
    public void SelectingARowChangesTheActiveIcon()
    {
        var catalog = new IconCatalogViewModel();
        IconEntry rocket = catalog.FilteredIcons.First(e => e.Name == "rocket");

        catalog.SelectedIcon = rocket;

        Assert.Same(rocket, catalog.ActiveIcon);
    }

    [Fact]
    public void ANullSelectionIsIgnoredByTheDesign()
    {
        var catalog = new IconCatalogViewModel();
        IconEntry chosen = catalog.ActiveIcon;

        catalog.SelectedIcon = null;

        Assert.Null(catalog.SelectedIcon);
        Assert.Same(chosen, catalog.ActiveIcon);
    }

    [Fact]
    public void Reset_PicksTheDefaultIconAndClearsTheSearch()
    {
        var catalog = new IconCatalogViewModel();
        catalog.SelectedIcon = catalog.FilteredIcons.First(e => e.Name == "rocket");
        catalog.SearchText = "acorn";

        catalog.Reset();

        Assert.Equal(string.Empty, catalog.SearchText);
        Assert.Equal(StudioDefaults.Icon, catalog.ActiveIcon.Kind);
        Assert.Same(catalog.ActiveIcon, catalog.SelectedIcon);
    }

    [Fact]
    public void ActiveIcon_IsAnnouncedOncePerPick()
    {
        // The preview hangs off this notification, so a silent change would leave it stale.
        var catalog = new IconCatalogViewModel();
        var announced = new List<string?>();
        catalog.PropertyChanged += (_, e) => announced.Add(e.PropertyName);

        catalog.SelectedIcon = catalog.FilteredIcons.First(e => e.Name == "rocket");

        Assert.Single(announced, nameof(IconCatalogViewModel.ActiveIcon));
    }
}
