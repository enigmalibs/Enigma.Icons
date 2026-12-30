using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Icons.AppIconStudio.Services;

/// <summary>Asks the file system on a thread-pool thread.</summary>
public sealed class FolderProbe : IFolderProbe
{
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is null.</exception>
    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);

        // Directory.Exists cannot be interrupted once it has started. WaitAsync lets the caller move on
        // at once and leaves the pool thread to finish on its own.
        return Task.Run(() => Directory.Exists(path), cancellationToken).WaitAsync(cancellationToken);
    }
}
