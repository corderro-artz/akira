using System.Globalization;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="BiosSnapshot"/> from the firmware tables in /sys/class/dmi/id.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class BiosSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<BiosSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Dmi.Path;

    /// <inheritdoc />
    private protected override BiosSnapshot Read(LinuxReader reader)
    {
        reader.RequireDirectory(Dmi.Path);
        var version = Dmi.Value(reader, "bios_version");
        var (major, minor) = Release(Dmi.Value(reader, "bios_release"));
        var (controllerMajor, controllerMinor) = Release(Dmi.Value(reader, "ec_firmware_release"));
        return new BiosSnapshot
        {
            Caption = version,
            EmbeddedControllerMajorVersion = controllerMajor,
            EmbeddedControllerMinorVersion = controllerMinor,
            Manufacturer = Dmi.Value(reader, "bios_vendor"),
            Name = version,
            PrimaryBios = true,
            ReleaseDate = DateOnly.TryParseExact(
                Dmi.Value(reader, "bios_date"), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null,
            SerialNumber = Dmi.Value(reader, "product_serial"),
            SmbiosBiosVersion = version,
            SmbiosPresent = true,
            SystemBiosMajorVersion = major,
            SystemBiosMinorVersion = minor,
        };
    }

    /// <summary>Splits the release of the firmware.</summary>
    /// <param name="value">The release, such as <c>1.25</c>.</param>
    /// <returns>Both numbers, or <c>null</c> for each that is not known.</returns>
    private static (byte? Major, byte? Minor) Release(string? value) =>
        value?.Split('.') is [var major, var minor] && byte.TryParse(major, out var a) && byte.TryParse(minor, out var b)
            ? (a, b)
            : (null, null);
}
