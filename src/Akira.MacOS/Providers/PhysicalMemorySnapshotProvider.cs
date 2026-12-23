namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="PhysicalMemorySnapshot"/> from the SMBIOS table of Intel Macs. Apple silicon
/// has no table and no modules: its memory is part of the processor.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class PhysicalMemorySnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<PhysicalMemorySnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "AppleSMBIOS";

    /// <inheritdoc />
    private protected override PhysicalMemorySnapshot[] Read(MacOSReader reader) =>
        SmbiosMemory.Read(reader.System.GetRegistryEntries(SourceName)
            .Select(entry => entry.Properties.GetValueOrDefault("SMBIOS") as byte[])
            .FirstOrDefault(table => table is not null) ?? throw new SourceMissingException("The SMBIOS table"));
}
