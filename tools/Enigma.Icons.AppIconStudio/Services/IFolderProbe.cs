using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Icons.AppIconStudio.Services;

/// <summary>Answers whether a directory exists, without blocking the caller.</summary>
/// <remarks>
/// Asking the file system is not free: a path on an unreachable network share can take seconds to
/// fail. The output panel asks while the user is typing, so the answer has to arrive asynchronously.
/// </remarks>
public interface IFolderProbe
{
    /// <summary>Checks a directory.</summary>
    /// <param name="path">The path to check.</param>
    /// <param name="cancellationToken">Stops waiting for the answer.</param>
    /// <returns>
    /// <see langword="true"/> when the directory exists. A malformed, inaccessible or unreachable path
    /// is <see langword="false"/>, not an error.
    /// </returns>
    /// <exception cref="System.OperationCanceledException"><paramref name="cancellationToken"/> was signalled.</exception>
    Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default);
}
