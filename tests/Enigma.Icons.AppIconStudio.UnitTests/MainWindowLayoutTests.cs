using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Icons.AppIconStudio.UnitTests.TestSupport;
using Xunit;

namespace Enigma.Icons.AppIconStudio.UnitTests;

/// <summary>Lays the real window out and checks that nothing the user needs is cut off.</summary>
public sealed class MainWindowLayoutTests
{
    [AvaloniaTheory]
    [InlineData(900)]     // the window's MinWidth
    [InlineData(1180)]    // the width it opens with
    public void EveryControl_EndsInsideItsPane(double width)
    {
        MainWindow window = Show(TestStudio.Create(), width);

        AssertNothingIsCutOff(window);

        window.Close();
    }

    [AvaloniaFact]
    public async Task CancelButton_FitsInTheNarrowestWindow_AndIsThereOnlyDuringAnExport()
    {
        MainWindowViewModel vm = TestStudio.Create();
        using var temp = new TempDirectory();
        await vm.Output.ChooseFolderAsync(temp.Path);
        MainWindow window = Show(vm, width: 900);
        Button cancel = window.GetVisualDescendants().OfType<Button>().Single(b => b.Content is "Cancel");
        Assert.False(cancel.IsEffectivelyVisible);

        Task export = vm.GenerateCommand.ExecuteAsync(null);
        window.UpdateLayout();

        Assert.True(cancel.IsEffectivelyVisible);
        AssertNothingIsCutOff(window);

        vm.CancelGenerateCommand.Execute(null);
        await export;
        Assert.False(cancel.IsEffectivelyVisible);

        window.Close();
    }

    private static void AssertNothingIsCutOff(MainWindow window)
    {
        List<Control> controls = window.GetVisualDescendants()
            .OfType<Control>()
            .Where(c => c.IsEffectivelyVisible && (IsForTheUser(c) || c is Image))
            .Where(c => !c.GetVisualAncestors().Any(a => a is ScrollBar or ListBox || IsForTheUser(a)))
            .ToList();

        // Two size lists of seven boxes, the text boxes, the sliders, the pickers and the buttons.
        Assert.True(controls.Count > 25, $"only {controls.Count} controls were found, so the test looks at the wrong tree");

        string[] cutOff = controls
            .Where(c => FindPane(c) is not null)
            .Select(c => (Control: c, Overflow: Overflow(c)))
            .Where(x => x.Overflow > 0.5)
            .Select(x => $"{x.Control.GetType().Name} by {x.Overflow:0} px")
            .ToArray();

        Assert.Empty(cutOff);
        Assert.All(controls, c => Assert.True(c.Bounds.Width >= 16, $"{c.GetType().Name} is {c.Bounds.Width:0} px wide"));
    }

    /// <summary>
    /// The control types the window is made of. A match inside another match is part of its template,
    /// such as the repeat buttons of a slider.
    /// </summary>
    private static bool IsForTheUser(Visual visual)
        => visual is Button or TextBox or Slider or ComboBox or ColorPicker;

    private static Border? FindPane(Visual visual)
        => visual.GetVisualAncestors().OfType<Border>().FirstOrDefault(b => b.Classes.Contains("pane"));

    /// <summary>How far the control's right edge lies beyond the content area of its pane.</summary>
    private static double Overflow(Control control)
    {
        Border pane = FindPane(control)
            ?? throw new InvalidOperationException("The control is not inside a pane.");
        Point right = control.TranslatePoint(new Point(control.Bounds.Width, 0), pane)
            ?? throw new InvalidOperationException("The control is not in the pane's tree.");

        return right.X - (pane.Bounds.Width - pane.Padding.Right - pane.BorderThickness.Right);
    }

    private static MainWindow Show(MainWindowViewModel viewModel, double width)
    {
        // The styles App.axaml gives the real application. Without them every control is an untemplated
        // blank and the size lists stay empty. Each test runs in an application of its own.
        Application application = Application.Current
            ?? throw new InvalidOperationException("The test is not running inside the headless application.");
        application.Styles.Add(new FluentTheme());
        application.Styles.Add(new StyleInclude((Uri?)null)
        {
            Source = new Uri("avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml"),
        });

        var window = new MainWindow(viewModel) { Width = width, Height = 820 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        return window;
    }
}
