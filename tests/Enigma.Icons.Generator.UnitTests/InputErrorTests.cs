using System;
using System.IO;
using Enigma.Icons.Generator.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Generator.UnitTests;

/// <summary>
/// Exit code 2: the input is unusable. Each test breaks one file of an otherwise valid corpus, and
/// expects a message that names the file and no output at all.
/// </summary>
public sealed class InputErrorTests : IDisposable
{
    private const string ValidPath = "<path d=\"M1,1Z\"/>";

    private readonly GeneratorSandbox _sandbox = new();

    public void Dispose() => _sandbox.Dispose();

    [Fact]
    public void AMissingInputDirectory()
    {
        Directory.Delete(_sandbox.Input, recursive: true);

        AssertRejected("the --input directory does not exist");
    }

    [Fact]
    public void AMissingWeightDirectory()
    {
        Directory.Delete(Path.Combine(_sandbox.Input, "light"), recursive: true);

        AssertRejected("the --input directory has no \"light\" subdirectory.");
    }

    [Fact]
    public void AnEmptyWeightDirectory()
    {
        File.Delete(_sandbox.IconPath("light", "a"));
        File.Delete(_sandbox.IconPath("light", "a-b"));

        AssertRejected("the \"light\" subdirectory contains no .svg file.");
    }

    [Fact]
    public void AnIconMissingFromOneWeight()
    {
        File.Delete(_sandbox.IconPath("duotone", "a-b"));

        AssertRejected("duotone: 1 missing, 0 extra", "missing from duotone: a-b");
    }

    [Fact]
    public void AnIconOnlyOneWeightHas()
    {
        _sandbox.WriteIcon("duotone", "zebra", GeneratorSandbox.Svg(ValidPath));

        AssertRejected("duotone: 0 missing, 1 extra", "extra in duotone: zebra");
    }

    [Theory]
    [InlineData("a.svg", "does not end with \"-bold.svg\"")]
    [InlineData("-bold.svg", "does not end with \"-bold.svg\"")]
    [InlineData("Upper-bold.svg", "\"Upper\" is not lower-case kebab-case")]
    [InlineData("a1-bold.svg", "\"a1\" is not lower-case kebab-case")]
    [InlineData("a--b-bold.svg", "\"a--b\" is not lower-case kebab-case")]
    public void AFileNameThatGivesNoIconName(string fileName, string reason)
    {
        File.WriteAllText(Path.Combine(_sandbox.Input, "bold", fileName), GeneratorSandbox.Svg(ValidPath));

        AssertRejected("bold/" + fileName, reason);
    }

    [Theory]
    [InlineData("", "it contains no <path> element.")]
    [InlineData("<circle r=\"1\"/>", "it contains no <path> element.")]
    [InlineData("<path/>", "missing or empty 'd'")]
    [InlineData("<path d=\"\"/>", "missing or empty 'd'")]
    [InlineData("<path d=\"  \"/>", "missing or empty 'd'")]
    [InlineData("<path d=\"M1,1&#9;Z\"/>", "contains a TAB or newline")]
    [InlineData("<path d=\"M1,1&#10;Z\"/>", "contains a TAB or newline")]
    [InlineData("<path d=\"@M1,1Z\"/>", "begins with '@'")]
    [InlineData("<path d=\"M1,1Z\" opacity=\"1.1\"/>", "not a number in [0,1]: \"1.1\"")]
    [InlineData("<path d=\"M1,1Z\" opacity=\"-0.1\"/>", "not a number in [0,1]: \"-0.1\"")]
    [InlineData("<path d=\"M1,1Z\" opacity=\"NaN\"/>", "not a number in [0,1]: \"NaN\"")]
    [InlineData("<path d=\"M1,1Z\" opacity=\"half\"/>", "not a number in [0,1]: \"half\"")]
    public void AnUnusablePath(string content, string reason)
    {
        _sandbox.WriteIcon("bold", "a", GeneratorSandbox.Svg(content));

        AssertRejected("bold/a-bold.svg: ", reason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0 0 256")]
    [InlineData("0 0 256 256 256")]
    [InlineData("0 0 wide 256")]
    [InlineData("0 0&#9;256 256")]
    public void AMalformedViewBox(string viewBox)
    {
        _sandbox.WriteIcon("bold", "a", GeneratorSandbox.Svg(ValidPath, viewBox));

        AssertRejected("bold/a-bold.svg: its 'viewBox' is not four numbers");
    }

    [Fact]
    public void AnAbsentViewBox()
    {
        _sandbox.WriteIcon("bold", "a", "<svg>" + ValidPath + "</svg>");

        AssertRejected("bold/a-bold.svg: its <svg> element has no 'viewBox' attribute.");
    }

    [Fact]
    public void AViewBoxThatDiffersWithinAWeight()
    {
        _sandbox.WriteIcon("bold", "a", GeneratorSandbox.Svg(ValidPath, "0 0 24 24"));

        AssertRejected("\"0 0 24 24\"", "\"0 0 256 256\"", "one view box per weight");
    }

    [Theory]
    [InlineData("<html/>", "its root element is <html>, not <svg>.")]
    [InlineData("<svg", "not well-formed XML")]
    [InlineData("", "not well-formed XML")]
    [InlineData("<!DOCTYPE svg [<!ENTITY x \"y\">]><svg viewBox=\"0 0 1 1\"><path d=\"M1,1Z\"/></svg>", "not well-formed XML")]
    public void ADocumentThatIsNotSvg(string document, string reason)
    {
        _sandbox.WriteIcon("bold", "a", document);

        AssertRejected(reason);
    }

    [Fact]
    public void AnOutputPathThatIsAFile()
    {
        File.WriteAllText(_sandbox.Output, "in the way");

        GeneratorResult result = _sandbox.Generate();

        Assert.Equal(2, result.ExitCode);
        Assert.StartsWith("error: ", result.Error, StringComparison.Ordinal);
        Assert.Equal("in the way", File.ReadAllText(_sandbox.Output));
    }

    private void AssertRejected(params string[] expectedInMessage)
    {
        GeneratorResult result = _sandbox.Generate();

        Assert.Equal(2, result.ExitCode);
        Assert.StartsWith("error: ", result.Error, StringComparison.Ordinal);
        Assert.All(expectedInMessage, part => Assert.Contains(part, result.Error, StringComparison.Ordinal));

        // The whole corpus is validated before the first byte is written.
        Assert.False(Directory.Exists(_sandbox.Output));
    }
}
