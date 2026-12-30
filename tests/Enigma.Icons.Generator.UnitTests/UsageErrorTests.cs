using System;
using System.IO;
using Enigma.Icons.Generator.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.Generator.UnitTests;

/// <summary>Exit code 1: the command line itself is wrong.</summary>
public sealed class UsageErrorTests
{
    [Theory]
    [InlineData("--input is required.")]
    [InlineData("--output is required.", "--input", "in")]
    [InlineData("--input is required.", "--output", "out", "--check")]
    [InlineData("--input requires a directory.", "--input")]
    [InlineData("--output requires a directory.", "--input", "in", "--output")]
    [InlineData("--output requires a non-empty directory.", "--input", "in", "--output", "")]
    [InlineData("--input was given more than once.", "--input", "in", "--input", "in")]
    [InlineData("--output was given more than once.", "--output", "out", "--output", "out")]
    [InlineData("--check was given more than once.", "--check", "--check")]
    [InlineData("unknown argument \"--force\".", "--input", "in", "--output", "out", "--force")]
    public void ABadCommandLine_PrintsTheReasonAndTheUsage(string reason, params string[] arguments)
    {
        GeneratorResult result = GeneratorSandbox.Run(arguments);

        Assert.Equal(1, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.StartsWith("error: " + reason, result.Error, StringComparison.Ordinal);
        Assert.Contains("usage: Enigma.Icons.Generator --input <dir> --output <dir> [--check]", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void ABadCommandLine_WritesNothing()
    {
        using var sandbox = new GeneratorSandbox();

        Assert.Equal(1, sandbox.Generate("--force").ExitCode);
        Assert.False(Directory.Exists(sandbox.Output));
    }
}
