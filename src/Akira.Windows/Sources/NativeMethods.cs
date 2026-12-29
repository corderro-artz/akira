using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Windows;

/// <summary>Functions of Windows.</summary>
internal static partial class NativeMethods
{
    /// <summary>Counts active processor groups. GetSystemTimes does not aggregate them on large systems.</summary>
    /// <returns>The number of groups.</returns>
    [LibraryImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial ushort GetActiveProcessorGroupCount();

    /// <summary>Reads the times of all processors since Windows started, in units of 100 ns.</summary>
    /// <param name="idle">The time without work.</param>
    /// <param name="kernel">The time in the kernel, which includes the idle time.</param>
    /// <param name="user">The time in programs.</param>
    /// <returns>Whether the times could be read.</returns>
    [LibraryImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetSystemTimes(out long idle, out long kernel, out long user);
}
