namespace GdUnit4.Tests.Core.Hooks;

using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

using GdUnit4.Core.Hooks;

using static Assertions;

using ExecutionContext = GdUnit4.Core.Execution.ExecutionContext;

[TestSuite]
public class WindowsStdOutHookTest
{
    private bool savedStdOutCaptureState;

    [Before]
    public void Before()
    {
        // The outer capture would take the same console the test hooks.
        savedStdOutCaptureState = ExecutionContext.Current!.IsCaptureStdOut;
        ExecutionContext.Current!.IsCaptureStdOut = false;
    }

    [After]
    public void After() => ExecutionContext.Current!.IsCaptureStdOut = savedStdOutCaptureState;

    /// <summary>
    ///     A stop that lands while the reader waits for the console lock must not break the reader's write. An
    ///     interrupt there drops the text, and on .NET 10 it surfaces as an unhandled ArgumentNullException that ends
    ///     the process.
    /// </summary>
    [TestCase]
    public void StopCaptureWhileTheReaderWaitsForTheConsoleLockKeepsTheText()
    {
        if (!OperatingSystem.IsWindows())
            return;

        using var hook = new WindowsStdOutHook();
        hook.StartCapture();
        var capture = Console.Out;
        using (var stdOut = Console.OpenStandardOutput())
        {
            lock (capture)
            {
                stdOut.Write(Encoding.UTF8.GetBytes("written by the engine"));
                Thread.Sleep(200);
                hook.StopCapture();
                Thread.Sleep(50);
            }
        }

        var clock = Stopwatch.StartNew();
        while (hook.GetCapturedOutput().Length == 0 && clock.ElapsedMilliseconds < 2000)
            Thread.Sleep(10);

        AssertThat(hook.GetCapturedOutput()).IsEqual("written by the engine");
    }
}
