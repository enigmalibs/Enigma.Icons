using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Enigma.Icons.AppIconStudio.Export;
using Enigma.Icons.AppIconStudio.Rendering;
using Enigma.Icons.AppIconStudio.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Enigma.Icons.AppIconStudio;

/// <summary>The Avalonia application, and the owner of the generic host that supplies its services.</summary>
/// <remarks>
/// Avalonia's lifetime runs the app and the host only provides services (SPEC §11): the host is
/// started, never run. The main window is <b>resolved</b> from the container rather than
/// constructed, so no code-behind ever instantiates a service.
/// </remarks>
public partial class App : Application
{
    private readonly UnhandledExceptionLogger _unhandledExceptions = new(Console.Error);
    private IHost? _host;

    /// <summary>Starts watching for unhandled exceptions, then loads the application XAML.</summary>
    public override void Initialize()
    {
        _unhandledExceptions.Register(Dispatcher.UIThread);
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>Builds and starts the host, then hands Avalonia its resolved main window.</summary>
    public override void OnFrameworkInitializationCompleted()
    {
        // Configuration is read beside the executable. The default is the working directory, which for a
        // desktop app is wherever it happened to be started from.
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            ContentRootPath = AppContext.BaseDirectory,
        });

        // Stateless and thread-confined to the UI thread by contract — one instance is right.
        builder.Services.AddSingleton<IIconRasterizer, AvaloniaIconRasterizer>();
        builder.Services.AddSingleton<IconExporter>();

        // Resolves the window per call; injecting it instead would close the
        // MainWindow -> ViewModel -> picker -> MainWindow cycle.
        builder.Services.AddSingleton<IFolderPicker, AvaloniaFolderPicker>();
        builder.Services.AddSingleton<IFolderProbe, FolderProbe>();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IconCatalogViewModel>();
        builder.Services.AddSingleton<OutputViewModel>();
        builder.Services.AddSingleton<MainWindowViewModel>();
        builder.Services.AddSingleton<MainWindow>();

        _host = builder.Build();
        _unhandledExceptions.UseLog(_host.Services.GetRequiredService<ILogger<UnhandledExceptionLogger>>());
        _host.Start();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = _host.Services.GetRequiredService<MainWindow>();
            desktop.Exit += OnExit;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        if (_host is null)
        {
            return;
        }

        // Exit runs on the UI thread as the lifetime shuts down, so the host is stopped
        // synchronously — there is no message loop left to await on.
        _host.StopAsync().GetAwaiter().GetResult();
        _unhandledExceptions.Dispose();
        _host.Dispose();
        _host = null;
    }
}
