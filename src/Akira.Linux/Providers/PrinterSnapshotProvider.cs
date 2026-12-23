namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="PrinterSnapshot"/> from the CUPS configuration. Needs root.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class PrinterSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<PrinterSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => CupsPrinters.Configuration;

    /// <inheritdoc />
    private protected override PrinterSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory("/etc/cups");
        return CupsPrinters.Read(reader.System.ReadText(SourceName), reader.HostName);
    }
}
