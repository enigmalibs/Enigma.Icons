using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Media;
using Enigma.Icons.AppIconStudio.Design;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Enigma.Icons.Phosphor;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>The caption beside the base name announces what the export will write, and nothing else.</summary>
public sealed class OutputCaptionTests
{
    private readonly OutputViewModel _output =
        new(new FakeFolderPicker(), new FakeFolderProbe(), new ManualTimeProvider());

    [Fact]
    public void AtTheDefaults_NamesTheIconAndTheFirstPng()
        => Assert.Equal("writes app.ico, app-256.png and 2 more PNG files", _output.OutputCaption);

    [Theory]
    [InlineData("writes app.ico", new[] { 16, 32 }, new int[0])]
    [InlineData("writes app-512.png", new int[0], new[] { 512 })]
    [InlineData("writes app.ico and app-1024.png", new[] { 256 }, new[] { 1024 })]
    [InlineData("writes app-16.png and 1 more PNG file", new int[0], new[] { 16, 64 })]
    [InlineData("writes app.ico, app-16.png and 1 more PNG file", new[] { 48 }, new[] { 16, 64 })]
    [InlineData("Nothing selected.", new int[0], new int[0])]
    public void FollowsTheTickedSizes(string expected, int[] icoSizes, int[] pngSizes)
    {
        Tick(_output.IcoSizes, icoSizes);
        Tick(_output.PngSizes, pngSizes);

        Assert.Equal(expected, _output.OutputCaption);

        if (icoSizes.Length + pngSizes.Length > 0)
        {
            _output.OutputDirectory = Path.GetTempPath();
            ExportRequest request = _output.CreateRequest(
                new IconDesign(PhosphorIcon.Acorn, PhosphorWeight.Fill, Colors.White, PlateFill.Solid(Colors.Blue)));

            Assert.Equal(request.IcoSizes.Count > 0, _output.OutputCaption.Contains(".ico", StringComparison.Ordinal));
            Assert.Equal(request.PngSizes.Count > 0, _output.OutputCaption.Contains(".png", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("logo", "writes logo.ico, logo-256.png and 2 more PNG files")]
    [InlineData("  logo  ", "writes logo.ico, logo-256.png and 2 more PNG files")]
    [InlineData("a/b", "Not a usable file name.")]
    [InlineData("", "Not a usable file name.")]
    public void FollowsTheBaseName(string baseName, string expected)
    {
        _output.BaseName = baseName;

        Assert.Equal(expected, _output.OutputCaption);
    }

    [Fact]
    public void Reset_RestoresIt()
    {
        string initial = _output.OutputCaption;
        _output.BaseName = "logo";
        Tick(_output.PngSizes, []);

        _output.Reset();

        Assert.Equal(initial, _output.OutputCaption);
    }

    private static void Tick(IEnumerable<SizeOption> options, int[] sizes)
    {
        foreach (SizeOption option in options)
        {
            option.IsSelected = sizes.Contains(option.SizePx);
        }
    }
}
