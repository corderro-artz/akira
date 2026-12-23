using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Looks up vendor and device names in the PCI ID database that most distributions install.</summary>
internal static class PciIds
{
    /// <summary>Where distributions install the database.</summary>
    private static readonly string[] Paths = ["/usr/share/hwdata/pci.ids", "/usr/share/misc/pci.ids"];

    /// <summary>
    /// The names that were found before. The database is larger than 1 MB, so a poll should not read it
    /// each time.
    /// </summary>
    private static readonly ConditionalWeakTable<ILinuxSystem, ConcurrentDictionary<(string, string), (string?, string?)>> Known = [];

    /// <summary>Returns the names for the PCI device at a /sys path, or <c>null</c> for unknown ones.</summary>
    /// <param name="reader">Reads the device and the database.</param>
    /// <param name="devicePath">Full path of the device, such as <c>/sys/class/net/eth0/device</c>.</param>
    /// <returns>The names.</returns>
    public static (string? Vendor, string? Device) Find(LinuxReader reader, string devicePath)
    {
        // The IDs are written as 0x10de.
        if (reader.Text($"{devicePath}/vendor") is not { Length: 6 } vendorId ||
            reader.Text($"{devicePath}/device") is not { Length: 6 } deviceId)
            return default;

        return Known.GetOrCreateValue(reader.System).GetOrAdd((vendorId, deviceId), id => Find(reader, id.Item1, id.Item2));
    }

    /// <summary>
    /// Searches the database. A line without a tab is a vendor, and the lines with one tab below it are
    /// its devices.
    /// </summary>
    /// <param name="reader">Reads the database.</param>
    /// <param name="vendorId">The ID of the vendor, such as <c>0x10de</c>.</param>
    /// <param name="deviceId">The ID of the device.</param>
    /// <returns>The names.</returns>
    private static (string? Vendor, string? Device) Find(LinuxReader reader, string vendorId, string deviceId)
    {
        var lines = Paths.Select(reader.Lines).FirstOrDefault(l => l.Length > 0) ?? [];
        string? vendor = null;
        foreach (var line in lines)
        {
            if (vendor is null)
            {
                if (line.StartsWith(vendorId[2..] + "  ", StringComparison.OrdinalIgnoreCase))
                    vendor = line[4..].Trim();
            }
            else if (line.StartsWith("\t" + deviceId[2..] + "  ", StringComparison.OrdinalIgnoreCase))
            {
                return (vendor, line[5..].Trim());
            }
            else if (line.Length > 0 && line[0] is not ('\t' or '#'))
            {
                break;
            }
        }

        return (vendor, null);
    }
}
