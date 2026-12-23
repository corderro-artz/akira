using System.Globalization;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="BiosSnapshot"/> from the device tree.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class BiosSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<BiosSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IODeviceTree";

    /// <inheritdoc />
    private protected override BiosSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        // Intel Macs describe their firmware here. On Apple silicon, the boot loader is the firmware.
        var rom = reader.System.GetRegistryEntry("IODeviceTree:/rom")?.Properties;
        var version = rom is null
            ? reader.System.GetRegistryEntry("IODeviceTree:/chosen")?.Properties.Text("system-firmware-version")
            : rom.Text("version");
        return new BiosSnapshot
        {
            Caption = version,
            Manufacturer = rom is null ? platform.Text("manufacturer") : rom.Text("vendor"),
            Name = version,
            PrimaryBios = true,
            ReleaseDate = DateOnly.TryParseExact(
                rom?.Text("release-date"), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null,
            SerialNumber = platform.Text("IOPlatformSerialNumber"),
            SmbiosBiosVersion = rom is null ? null : version,
            SmbiosPresent = rom is not null,
            Version = version,
        };
    }
}
