using System;
using System.IO;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Enigma.Icons.AppIconStudio.Services;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>Each source of unhandled exceptions is recorded once, at its level, and never handled.</summary>
public sealed class UnhandledExceptionLoggerTests : IDisposable
{
    private readonly StringWriter _fallback = new();
    private readonly RecordingLogger<UnhandledExceptionLogger> _logger = new();
    private readonly UnhandledExceptionLogger _unhandled;

    public UnhandledExceptionLoggerTests() => _unhandled = new UnhandledExceptionLogger(_fallback);

    public void Dispose() => _unhandled.Dispose();

    [AvaloniaFact]
    public void AnExceptionOnTheUiThread_IsLoggedAndStillThrown()
    {
        var exception = new InvalidOperationException("boom");
        _unhandled.Register(Dispatcher.UIThread);
        _unhandled.UseLog(_logger);

        Dispatcher.UIThread.Post(() => throw exception);

        Assert.Same(exception, Assert.Throws<InvalidOperationException>(() => Dispatcher.UIThread.RunJobs()));
        AssertLoggedOnce(LogLevel.Critical, exception);

        // What the AppDomain event does next with the same exception, once it has left Main.
        _unhandled.ReportFatal(exception);
        AssertLoggedOnce(LogLevel.Critical, exception);
    }

    [Fact]
    public void AnUnobservedTaskException_IsAnError()
    {
        var exception = new AggregateException(new IOException("gone"));
        _unhandled.UseLog(_logger);

        _unhandled.ReportUnobserved(exception);

        AssertLoggedOnce(LogLevel.Error, exception);
    }

    [Fact]
    public void BeforeThereIsALog_TheFallbackGetsTheWholeException()
    {
        _unhandled.ReportFatal(new InvalidOperationException("no display"));
        _unhandled.ReportUnobserved(new AggregateException(new IOException("gone")));

        Assert.Contains("System.InvalidOperationException: no display", _fallback.ToString(), StringComparison.Ordinal);
        Assert.Contains("System.IO.IOException: gone", _fallback.ToString(), StringComparison.Ordinal);
    }

    [AvaloniaFact]
    public void AfterDispose_NothingIsObserved()
    {
        _unhandled.Register(Dispatcher.UIThread);
        _unhandled.UseLog(_logger);
        _unhandled.Dispose();

        Dispatcher.UIThread.Post(() => throw new InvalidOperationException("late"));

        Assert.Throws<InvalidOperationException>(() => Dispatcher.UIThread.RunJobs());
        Assert.Empty(_logger.Entries);
    }

    private void AssertLoggedOnce(LogLevel level, Exception exception)
    {
        (LogLevel actualLevel, Exception? actual, _) = Assert.Single(_logger.Entries);
        Assert.Equal(level, actualLevel);
        Assert.Same(exception, actual);
        Assert.Empty(_fallback.ToString());
    }
}
