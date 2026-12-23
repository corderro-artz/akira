namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="TimeZoneSnapshot"/> from the local time zone, which .NET loads from /etc/localtime.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class TimeZoneSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<TimeZoneSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/etc/localtime";

    /// <inheritdoc />
    private protected override TimeZoneSnapshot Read(MacOSReader reader) => TimeZones.Describe(reader.TimeZone);
}
