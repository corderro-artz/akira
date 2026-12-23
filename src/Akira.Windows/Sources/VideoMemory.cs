using System.Security;
using Microsoft.Win32;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Reads the memory size that a graphics driver stores in the registry. WMI has it only as a
/// 32-bit number, which cannot hold 4 GB.
/// </summary>
internal static class VideoMemory
{
    /// <summary>
    /// The smallest size that can stand for 4 GB or more. Drivers do not report that to WMI in the same
    /// way, but never as less than this.
    /// </summary>
    private const uint LimitOfWmi = 0xFFF00000;

    /// <summary>Returns the size in bytes, or <c>null</c> if the driver does not store it.</summary>
    /// <param name="deviceId">The Plug and Play device ID of the adapter.</param>
    /// <returns>The size, or <c>null</c>.</returns>
    public static ulong? Read(string deviceId)
    {
        const string control = @"SYSTEM\CurrentControlSet";
        try
        {
            using var device = Registry.LocalMachine.OpenSubKey($@"{control}\Enum\{deviceId}");
            if (device?.GetValue("Driver") is not string driverKey)
                return null;

            using var driver = Registry.LocalMachine.OpenSubKey($@"{control}\Control\Class\{driverKey}");
            return driver?.GetValue("HardwareInformation.qwMemorySize") is long and > 0 and var size ? (ulong)size : null;
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            return null;
        }
    }

    /// <summary>Returns the size that WMI reports, or <c>null</c> if it is only the limit.</summary>
    /// <param name="size">The size that WMI reports.</param>
    /// <returns>The size, or <c>null</c>.</returns>
    public static uint? BelowLimit(uint? size) => size < LimitOfWmi ? size : null;
}
