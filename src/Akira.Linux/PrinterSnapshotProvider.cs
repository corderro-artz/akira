namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="PrinterSnapshot"/> from the CUPS configuration. Needs root.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class PrinterSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<PrinterSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => CupsPrinters.Configuration;

    private protected override PrinterSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory("/etc/cups");
        return CupsPrinters.Read(reader.System.ReadText(SourceName), reader.HostName);
    }
}
