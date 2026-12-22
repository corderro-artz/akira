using System.Globalization;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="BIOSSnapshot"/> from the firmware tables in /sys/class/dmi/id.</summary>
/// <param name="system">The system to read.</param>
public sealed class BIOSSnapshotProvider(ILinuxSystem system) : LinuxSnapshotProvider<BIOSSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Dmi.Path;

    private protected override BIOSSnapshot Read(LinuxReader reader)
    {
        reader.RequireDirectory(Dmi.Path);
        var version = Dmi.Value(reader, "bios_version");
        var (major, minor) = Release(Dmi.Value(reader, "bios_release"));
        var (controllerMajor, controllerMinor) = Release(Dmi.Value(reader, "ec_firmware_release"));
        return new BIOSSnapshot
        {
            Caption = version,
            EmbeddedControllerMajorVersion = controllerMajor,
            EmbeddedControllerMinorVersion = controllerMinor,
            Manufacturer = Dmi.Value(reader, "bios_vendor"),
            Name = version,
            PrimaryBIOS = true,
            ReleaseDate = DateOnly.TryParseExact(
                Dmi.Value(reader, "bios_date"), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null,
            SerialNumber = Dmi.Value(reader, "product_serial"),
            SMBIOSBIOSVersion = version,
            SMBIOSPresent = true,
            SystemBiosMajorVersion = major,
            SystemBiosMinorVersion = minor,
        };
    }

    private static (byte? Major, byte? Minor) Release(string? value) =>
        value?.Split('.') is [var major, var minor] && byte.TryParse(major, out var a) && byte.TryParse(minor, out var b)
            ? (a, b)
            : (null, null);
}
