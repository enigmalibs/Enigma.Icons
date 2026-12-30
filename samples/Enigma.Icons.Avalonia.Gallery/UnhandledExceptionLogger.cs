using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using Microsoft.Extensions.Logging;

namespace Enigma.Icons.Avalonia.Gallery;

/// <summary>Leaves a trace of the exceptions nothing else caught.</summary>
/// <remarks>
/// <para>
/// It observes and never intervenes. After an exception nobody expected the state of the app is unknown,
/// so the process is left to end the way it would have; no event is marked as handled.
/// </para>
/// <para>
/// The app-icon studio has a copy of this class. The two apps share no project, and one class does not justify one.
/// </para>
/// </remarks>
public sealed class UnhandledExceptionLogger : IDisposable
{
    private readonly TextWriter _fallback;
    private ILogger? _logger;
    private Dispatcher? _dispatcher;
    private Exception? _lastFatal;

    /// <summary>Creates the logger. It does nothing until <see cref="Register"/> is called.</summary>
    /// <param name="fallback">Takes the exceptions that occur before there is a log.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fallback"/> is null.</exception>
    public UnhandledExceptionLogger(TextWriter fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);
        _fallback = fallback;
    }

    /// <summary>Starts observing the UI thread, every other thread, and tasks nobody awaited.</summary>
    /// <param name="dispatcher">The UI thread's dispatcher.</param>
    /// <exception cref="ArgumentNullException"><paramref name="dispatcher"/> is null.</exception>
    public void Register(Dispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);

        _dispatcher = dispatcher;
        dispatcher.UnhandledException += OnDispatcherException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    /// <summary>Reports to the app's log from now on, instead of to the fallback.</summary>
    /// <param name="logger">The host's logger.</param>
    /// <exception cref="ArgumentNullException"><paramref name="logger"/> is null.</exception>
    public void UseLog(ILogger<UnhandledExceptionLogger> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <summary>Records an exception that ends the app.</summary>
    /// <param name="exception">The exception.</param>
    /// <remarks>
    /// One exception on the UI thread arrives twice: from the dispatcher, then again once it has left
    /// <c>Main</c>. It is recorded once.
    /// </remarks>
    public void ReportFatal(Exception exception)
    {
        if (ReferenceEquals(exception, _lastFatal))
        {
            return;
        }

        _lastFatal = exception;

        if (_logger is null)
        {
            _fallback.WriteLine("The app could not start: " + exception);
            return;
        }

        _logger.LogCritical(exception, "An unexpected error ends the app");
    }

    /// <summary>Records the exception of a task nobody awaited. The app goes on.</summary>
    /// <param name="exception">The task's exception.</param>
    public void ReportUnobserved(AggregateException exception)
    {
        if (_logger is null)
        {
            _fallback.WriteLine("A background task failed: " + exception);
            return;
        }

        _logger.LogError(exception, "A background task failed and nothing was waiting for it");
    }

    /// <summary>Stops observing.</summary>
    public void Dispose()
    {
        if (_dispatcher is null)
        {
            return;
        }

        _dispatcher.UnhandledException -= OnDispatcherException;
        AppDomain.CurrentDomain.UnhandledException -= OnDomainException;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
        _dispatcher = null;
    }

    private void OnDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
        => ReportFatal(e.Exception);

    // Anything but an Exception can only come from code written in another language.
    private void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        => ReportFatal(e.ExceptionObject as Exception ?? new InvalidOperationException(e.ExceptionObject.ToString()));

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        => ReportUnobserved(e.Exception);
}
