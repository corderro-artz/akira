using System.Globalization;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="BIOSSnapshot"/> from the device tree.</summary>
/// <param name="system">The system to read.</param>
public sealed class BIOSSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<BIOSSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IODeviceTree";

    private protected override BIOSSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        // Intel Macs describe their firmware here. On Apple silicon, the boot loader is the firmware.
        var rom = reader.System.GetRegistryEntry("IODeviceTree:/rom")?.Properties;
        var version = rom is null
            ? reader.System.GetRegistryEntry("IODeviceTree:/chosen")?.Properties.Text("system-firmware-version")
            : rom.Text("version");
        return new BIOSSnapshot
        {
            Caption = version,
            Manufacturer = rom is null ? platform.Text("manufacturer") : rom.Text("vendor"),
            Name = version,
            PrimaryBIOS = true,
            ReleaseDate = DateOnly.TryParseExact(
                rom?.Text("release-date"), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null,
            SerialNumber = platform.Text("IOPlatformSerialNumber"),
            SMBIOSBIOSVersion = rom is null ? null : version,
            SMBIOSPresent = rom is not null,
            Version = version,
        };
    }
}
