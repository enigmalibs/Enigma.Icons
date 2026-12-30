using System;
using System.IO;
using Enigma.Icons.Generator.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Generator.UnitTests;

/// <summary>Exit code 3: <c>--check</c> compares, reports and never writes.</summary>
public sealed class CheckTests : IDisposable
{
    private const string BoldDat = "Assets/phosphor.bold.dat";

    private readonly GeneratorSandbox _sandbox = new();

    public CheckTests() => Assert.Equal(0, _sandbox.Generate().ExitCode);

    public void Dispose() => _sandbox.Dispose();

    [Fact]
    public void FreshlyGeneratedAssets_Match()
    {
        GeneratorResult result = _sandbox.Generate("--check");

        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains("8 artifacts match the committed bytes.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void OneChangedByte_IsReportedWithItsOffset_AndLeftAlone()
    {
        byte[] altered = _sandbox.ReadOutput()[BoldDat];
        altered[5] ^= 1;
        File.WriteAllBytes(PathOf(BoldDat), altered);

        AssertStale($"{BoldDat}: {altered.Length} bytes on disk, {altered.Length} bytes generated; first difference at offset 5.");

        Assert.Equal(altered, File.ReadAllBytes(PathOf(BoldDat)));
    }

    [Fact]
    public void ATruncatedArtifact_IsReportedWithWhereItEnds()
    {
        byte[] full = _sandbox.ReadOutput()[BoldDat];
        File.WriteAllBytes(PathOf(BoldDat), full[..10]);

        AssertStale($"{BoldDat}: 10 bytes on disk, {full.Length} bytes generated; identical up to offset 10, then truncated or extended.");
    }

    [Fact]
    public void AMissingArtifact_IsReportedAndNotCreated()
    {
        File.Delete(PathOf(BoldDat));

        AssertStale(BoldDat + ": missing.");

        Assert.False(File.Exists(PathOf(BoldDat)));
    }

    [Fact]
    public void AChangedIcon_MakesTheAssetsStale_UntilTheyAreRegenerated()
    {
        _sandbox.WriteIcon("bold", "a", GeneratorSandbox.Svg("<path d=\"M9,9Z\"/>"));

        Assert.Equal(3, _sandbox.Generate("--check").ExitCode);
        Assert.Equal(0, _sandbox.Generate().ExitCode);
        Assert.Equal(0, _sandbox.Generate("--check").ExitCode);
    }

    [Fact]
    public void AMissingOutputDirectory_IsAnInputError()
    {
        Directory.Delete(_sandbox.Output, recursive: true);

        GeneratorResult result = _sandbox.Generate("--check");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("the --output directory does not exist", result.Error, StringComparison.Ordinal);
        Assert.False(Directory.Exists(_sandbox.Output));
    }

    private string PathOf(string artifact) => Path.Combine([_sandbox.Output, .. artifact.Split('/')]);

    /// <summary>Checks, and expects exactly one artifact to be reported.</summary>
    private void AssertStale(string expectedReport)
    {
        GeneratorResult result = _sandbox.Generate("--check");

        Assert.Equal(3, result.ExitCode);

        string report = Assert.Single(
            result.Error.Split(Environment.NewLine),
            line => line.StartsWith("  ", StringComparison.Ordinal));
        Assert.Equal(expectedReport, report.Trim());
    }
}
