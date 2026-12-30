using Avalonia;
using Avalonia.Headless;
using Enigma.Icons.Avalonia.UnitTests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Enigma.Icons.Avalonia.UnitTests;

/// <summary>
/// The headless Avalonia application every test runs inside. A plain <c>Application</c> with no
/// Fluent theme: nothing under test is templated, so there is no style to load.
/// </summary>
/// <remarks>
/// <para>
/// This fixture is required even for the pure geometry tests. <c>Geometry.Parse</c> needs the
/// platform render interface, and a test method missing <c>[AvaloniaFact]</c> fails with an obscure
/// "Unable to locate IPlatformRenderInterface" rather than an assertion failure.
/// </para>
/// <para>
/// <b><c>UseHeadlessDrawing = false</c> plus <c>UseSkia()</c> is load-bearing.</b> The headless
/// platform's own backend is a stub whose <c>FillContains</c> is a bounds check: a fill-rule test
/// passes against it whatever the rule is.
/// </para>
/// </remarks>
public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<Application>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .UseSkia();
}
