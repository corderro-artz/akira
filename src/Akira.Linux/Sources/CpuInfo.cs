using System.Globalization;

namespace Vaporsoft.Akira.Linux;

/// <summary>The processors, from /proc/cpuinfo.</summary>
internal static class CpuInfo
{
    /// <summary>The file with one block for each logical processor.</summary>
    public const string Path = "/proc/cpuinfo";

    /// <summary>Reads all processors.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>One item for each physical processor.</returns>
    public static IReadOnlyList<CpuPackage> Read(LinuxReader reader) =>
        [.. (reader.Text(Path) ?? "")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(block => Parse.KeyValues(block.Split('\n'), ':'))
            // ARM kernels end with a block about the board, which has no processor number.
            .Where(entry => entry.ContainsKey("processor"))
            .GroupBy(entry => Valid(entry.Get("physical id"))
                ?? Valid(reader.Text($"/sys/devices/system/cpu/cpu{entry["processor"]}/topology/physical_package_id"))
                ?? "?")
            .Select(group => new CpuPackage(group.Key, [.. group]))];
    /// <summary>Rejects the kernel's unknown negative package sentinel.</summary>
    /// <param name="value">Reported package number.</param>
    /// <returns>A normalized nonnegative ID, or null.</returns>
    private static string? Valid(string? value) =>
        uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var id) ? id.ToString(CultureInfo.InvariantCulture) : null;
}
