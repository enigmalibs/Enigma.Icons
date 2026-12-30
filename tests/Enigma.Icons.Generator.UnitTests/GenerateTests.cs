using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Enigma.Icons.Generator.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Generator.UnitTests;

/// <summary>Exit code 0: what is written, and that it is the same every time.</summary>
public sealed class GenerateTests : IDisposable
{
    private readonly GeneratorSandbox _sandbox = new();

    public void Dispose() => _sandbox.Dispose();

    [Fact]
    public void AValidCorpus_WritesTheEightArtifacts()
    {
        GeneratorResult result = _sandbox.Generate();

        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains("8 artifacts written.", result.Output, StringComparison.Ordinal);
        Assert.Equal(
            GeneratorSandbox.WeightNames
                .Select(w => $"Assets/phosphor.{w}.dat")
                .Append("PhosphorIcon.g.cs")
                .Append("PhosphorIconNames.g.cs")
                .Order(StringComparer.Ordinal),
            _sandbox.ReadOutput().Keys);
    }

    [Fact]
    public void ADatFile_CarriesTheHeaderTheIconsAndTheNormalizedOpacity()
    {
        _sandbox.Generate();

        // Sorted by icon name, although "a-b-bold.svg" sorts before "a-bold.svg" as a file name.
        // "0.20" becomes "0.2", and an opacity of 1 is left out.
        Assert.Equal(
            "v1\tbold\t0 0 256 256\t2\na\tM1,1Z\na-b\t@0.2:M2,2Z\tM3,3Z\n",
            Encoding.UTF8.GetString(_sandbox.ReadOutput()["Assets/phosphor.bold.dat"]));
    }

    [Fact]
    public void TheEnum_HasOneMemberPerIconInDatOrder()
    {
        _sandbox.Generate();

        string[] members = Encoding.UTF8.GetString(_sandbox.ReadOutput()["PhosphorIcon.g.cs"])
            .Split('\n')
            .Where(line => line.StartsWith("    ", StringComparison.Ordinal) && line.EndsWith(','))
            .Select(line => line.Trim(' ', ','))
            .ToArray();

        Assert.Equal(["A", "AB"], members);
    }

    [Fact]
    public void EveryArtifact_IsUtf8WithoutBomAndWithLfOnly()
    {
        _sandbox.Generate();

        Assert.All(_sandbox.ReadOutput(), artifact =>
        {
            Assert.NotEqual(0xEF, artifact.Value[0]);
            Assert.DoesNotContain((byte)'\r', artifact.Value);
            Assert.Equal((byte)'\n', artifact.Value[^1]);
        });
    }

    [Fact]
    public void ASecondRun_ProducesTheSameBytes()
    {
        _sandbox.Generate();
        SortedDictionary<string, byte[]> first = _sandbox.ReadOutput();

        _sandbox.Generate();

        Assert.Equal(first, _sandbox.ReadOutput());
    }

    [Fact]
    public void ArtworkTheFormatCannotCarry_IsReportedButDoesNotFail()
    {
        _sandbox.WriteIcon("fill", "a", GeneratorSandbox.Svg("<circle r=\"1\"/><path d=\"M1,1Z\" stroke=\"red\"/>"));

        GeneratorResult result = _sandbox.Generate();

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("warning:", result.Error, StringComparison.Ordinal);
        Assert.Contains("element <circle>: 1", result.Error, StringComparison.Ordinal);
        Assert.Contains("<path> attribute stroke: 1", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void AFileThatIsNotSvg_IsIgnored()
    {
        File.WriteAllText(Path.Combine(_sandbox.Input, "bold", "README.txt"), "not an icon");

        Assert.Equal(0, _sandbox.Generate().ExitCode);
    }
}
