using System;
using System.IO;
using System.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Platform;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>The studio's own icon is embedded, complete and attached to its window.</summary>
public sealed class AppIconTests
{
    [AvaloniaFact]
    public void TheEmbeddedIcon_HoldsEveryFrameFrom16To256()
    {
        using Stream stream = AssetLoader.Open(new Uri("avares://Enigma.Icons.AppIconStudio/Assets/app.ico"));
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);

        IcoReader.Directory icon = IcoReader.Parse(bytes.ToArray());

        Assert.Equal([16, 24, 32, 48, 64, 128, 256], icon.Entries.Select(e => e.SizePx));
    }

    [AvaloniaFact]
    public void TheWindow_UsesIt() => Assert.NotNull(new MainWindow(TestStudio.Create()).Icon);
}
