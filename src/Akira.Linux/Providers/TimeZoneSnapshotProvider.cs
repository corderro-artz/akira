namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="TimeZoneSnapshot"/> from the local time zone, which .NET loads from /etc/localtime.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
/// <param name="timeZone">The time zone to describe, or <c>null</c> for the local one.</param>
public sealed class TimeZoneSnapshotProvider(ILinuxSystem? system = null, TimeZoneInfo? timeZone = null)
    : LinuxSnapshotProvider<TimeZoneSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/etc/localtime";

    /// <inheritdoc />
    private protected override TimeZoneSnapshot Read(LinuxReader reader) =>
        TimeZones.Describe(timeZone ?? reader.TimeZone);
}
