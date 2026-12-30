using System;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Icons.AppIconStudio.Services;

/// <summary>Asks the user for a directory.</summary>
/// <remarks>
/// An interface only so the ViewModel does not reach into Avalonia's application lifetime itself. It
/// never fails: a dismissed dialog, a platform with no folder picker, and a picker that fails all
/// report the same thing — no folder.
/// </remarks>
public interface IFolderPicker
{
    /// <summary>Shows a folder picker.</summary>
    /// <param name="suggestedStartLocation">
    /// Where the dialog should open, or null for the platform's default. A path that does not exist
    /// is ignored rather than treated as an error.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels until the dialog is shown. An open dialog belongs to the platform and only the user closes it.
    /// </param>
    /// <returns>The chosen directory's local path, or null when nothing was chosen.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="cancellationToken"/> was signalled before the dialog was shown.
    /// </exception>
    Task<string?> PickFolderAsync(string? suggestedStartLocation, CancellationToken cancellationToken = default);
}
