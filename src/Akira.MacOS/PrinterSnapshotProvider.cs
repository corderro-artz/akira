namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="PrinterSnapshot"/> from the CUPS configuration. Needs root.</summary>
/// <param name="system">The system to read.</param>
public sealed class PrinterSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<PrinterSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => CupsPrinters.Configuration;

    private protected override PrinterSnapshot[] Read(MacOSReader reader)
    {
        reader.RequireDirectory("/etc/cups");
        return CupsPrinters.Read(reader.System.ReadText(SourceName), reader.HostName);
    }
}
