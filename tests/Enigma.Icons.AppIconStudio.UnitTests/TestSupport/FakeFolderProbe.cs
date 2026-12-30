using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Icons.AppIconStudio.Services;

namespace Enigma.Icons.AppIconStudio.UnitTests.TestSupport;

/// <summary>A folder probe that records every question and answers as the test tells it to.</summary>
public sealed class FakeFolderProbe : IFolderProbe
{
    /// <summary>The paths asked about, in order.</summary>
    public List<string> Asked { get; } = [];

    /// <summary>The answer for a path. Every folder exists unless the test says otherwise.</summary>
    public Func<string, Task<bool>> Answer { get; set; } = _ => Task.FromResult(true);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        Asked.Add(path);

        // Deliberately deaf to the token: the ViewModel must ignore a late answer by itself.
        return Answer(path);
    }
}
