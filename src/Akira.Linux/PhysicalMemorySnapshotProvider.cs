namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="PhysicalMemorySnapshot"/> from the SMBIOS table. Needs root.</summary>
/// <param name="system">The system to read.</param>
public sealed class PhysicalMemorySnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<PhysicalMemorySnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/sys/firmware/dmi/tables/DMI";

    private protected override PhysicalMemorySnapshot[] Read(LinuxReader reader) =>
        SmbiosMemory.Read(reader.System.ReadBytes(SourceName) ?? throw new SourceMissingException(SourceName));
}
