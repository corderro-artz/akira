using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Looks up vendor and device names in the PCI ID database that most distributions install.</summary>
internal static class PciIds
{
    private static readonly string[] Paths = ["/usr/share/hwdata/pci.ids", "/usr/share/misc/pci.ids"];

    // The database is larger than 1 MB, so a poll should not read it each time.
    private static readonly ConditionalWeakTable<ILinuxSystem, ConcurrentDictionary<(string, string), (string?, string?)>> Known = [];

    /// <summary>Returns the names for the PCI device at a /sys path, or <c>null</c> for unknown ones.</summary>
    public static (string? Vendor, string? Device) Find(LinuxReader reader, string devicePath)
    {
        // The IDs are written as 0x10de.
        if (reader.Text($"{devicePath}/vendor") is not { Length: 6 } vendorId ||
            reader.Text($"{devicePath}/device") is not { Length: 6 } deviceId)
            return default;

        return Known.GetOrCreateValue(reader.System).GetOrAdd((vendorId, deviceId), id => Find(reader, id.Item1, id.Item2));
    }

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
