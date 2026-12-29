namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Measures the load of all processors together. The LoadPercentage of Win32_Processor takes a
/// second, and is often far too high.
/// </summary>
internal static class ProcessorLoad
{
    /// <summary>
    /// How long to measure. The times advance in steps of about 16 ms, so a much shorter window would
    /// be inaccurate.
    /// </summary>
    private static readonly TimeSpan Window = TimeSpan.FromMilliseconds(200);

    /// <summary>Measures the load, which blocks for the length of the window.</summary>
    /// <returns>The load in percent, or <c>null</c> if it cannot be measured.</returns>
    public static ushort? Measure()
    {
        // GetSystemTimes reports only one group on machines with multiple groups.
        if (NativeMethods.GetActiveProcessorGroupCount() != 1)
            return null;

        var before = ReadTimes();
        Thread.Sleep(Window);
        return Between(before, ReadTimes());
    }

    /// <summary>Calculates the load between two readings of the processor times.</summary>
    /// <param name="before">The first reading.</param>
    /// <param name="after">The second reading.</param>
    /// <returns>The load in percent, or <c>null</c> if no time has passed.</returns>
    public static ushort? Between((long Idle, long Total) before, (long Idle, long Total) after)
    {
        var total = after.Total - before.Total;
        var idle = (double)(after.Idle - before.Idle);
        return total > 0 ? (ushort)Math.Round(100 * Math.Clamp(1 - (idle / total), 0, 1)) : null;
    }

    /// <summary>Reads how long the processors have been idle, and have run in total.</summary>
    /// <returns>The times, in units of 100 ns.</returns>
    private static (long Idle, long Total) ReadTimes() =>
        // The time in the kernel includes the idle time.
        NativeMethods.GetSystemTimes(out var idle, out var kernel, out var user) ? (idle, kernel + user) : default;
}
