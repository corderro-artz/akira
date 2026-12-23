namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="PrinterSnapshot"/> from the CUPS configuration. Needs root.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class PrinterSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<PrinterSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => CupsPrinters.Configuration;

    /// <inheritdoc />
    private protected override PrinterSnapshot[] Read(MacOSReader reader)
    {
        reader.RequireDirectory("/etc/cups");
        return CupsPrinters.Read(reader.System.ReadText(SourceName), reader.HostName);
    }
}
