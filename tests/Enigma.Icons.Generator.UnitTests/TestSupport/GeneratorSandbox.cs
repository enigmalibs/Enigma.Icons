using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Enigma.Icons.Generator.UnitTests.TestSupport;

/// <summary>
/// A temporary directory holding a tiny, valid icon corpus and an output folder, plus the means to run
/// the tool on them. A test breaks one thing and looks at the exit code.
/// </summary>
internal sealed class GeneratorSandbox : IDisposable
{
    /// <summary>The weight directories the tool requires, spelled out so the tests do not trust the tool.</summary>
    internal static readonly string[] WeightNames = ["thin", "light", "regular", "bold", "fill", "duotone"];

    private readonly string _root = Path.Combine(Path.GetTempPath(), "enigma-generator-" + Guid.NewGuid().ToString("N"));

    /// <summary>Creates the corpus: the icons "a" and "a-b" in all six weights.</summary>
    internal GeneratorSandbox()
    {
        Input = Path.Combine(_root, "in");
        Output = Path.Combine(_root, "out");

        foreach (string weight in WeightNames)
        {
            Directory.CreateDirectory(Path.Combine(Input, weight));
            WriteIcon(weight, "a", Svg("<path d=\"M1,1Z\"/>"));
            WriteIcon(weight, "a-b", Svg("<path d=\"M2,2Z\" opacity=\"0.20\"/><path d=\"M3,3Z\"/>"));
        }
    }

    /// <summary>The <c>--input</c> directory.</summary>
    internal string Input { get; }

    /// <summary>The <c>--output</c> directory. The tool creates it.</summary>
    internal string Output { get; }

    /// <summary>Wraps markup in the root element every upstream file has.</summary>
    internal static string Svg(string content, string viewBox = "0 0 256 256")
        => $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"{viewBox}\" fill=\"currentColor\">{content}</svg>";

    /// <summary>Path of one icon file, named the way upstream names it.</summary>
    internal string IconPath(string weight, string name)
        => Path.Combine(Input, weight, name + (weight == "regular" ? string.Empty : "-" + weight) + ".svg");

    /// <summary>Writes or replaces one icon.</summary>
    internal void WriteIcon(string weight, string name, string svg) => File.WriteAllText(IconPath(weight, name), svg);

    /// <summary>Runs the tool on this corpus.</summary>
    internal GeneratorResult Generate(params string[] extraArguments)
        => Run(["--input", Input, "--output", Output, .. extraArguments]);

    /// <summary>Runs the tool with exactly these arguments.</summary>
    internal static GeneratorResult Run(params string[] arguments)
    {
        TextWriter originalOut = Console.Out;
        TextWriter originalError = Console.Error;
        using var output = new StringWriter();
        using var error = new StringWriter();

        try
        {
            Console.SetOut(output);
            Console.SetError(error);
            int exitCode = Program.Main(arguments);

            return new GeneratorResult(exitCode, output.ToString(), error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    /// <summary>Every file below the output directory with its content, by relative path.</summary>
    internal SortedDictionary<string, byte[]> ReadOutput()
        => new(
            Directory.EnumerateFiles(Output, "*", SearchOption.AllDirectories)
                .ToDictionary(p => Path.GetRelativePath(Output, p).Replace('\\', '/'), File.ReadAllBytes),
            StringComparer.Ordinal);

    /// <inheritdoc />
    public void Dispose() => Directory.Delete(_root, recursive: true);
}

/// <summary>What one run of the tool returned and printed.</summary>
internal sealed record GeneratorResult(int ExitCode, string Output, string Error);
