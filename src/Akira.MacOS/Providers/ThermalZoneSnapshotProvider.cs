namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="ThermalZoneSnapshot"/> from the system management controller. The
/// sensors have a key such as <c>TC0P</c> as their only name.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ThermalZoneSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<ThermalZoneSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "AppleSMC";

    /// <inheritdoc />
    private protected override ThermalZoneSnapshot[] Read(MacOSReader reader)
    {
        var sensors = reader.System.ReadSensors('T') ?? throw new SourceMissingException(SourceName);
        return [.. from sensor in sensors
                   // Sensors that this model does not have report zero or an impossible value.
                   where sensor.Value is > 0 and < 150
                   orderby sensor.Key
                   select new ThermalZoneSnapshot
                   {
                       Active = true,
                       CurrentTemperature = (uint)((sensor.Value + 273.15) * 10),
                       InstanceName = sensor.Key,
                   }];
    }
}
