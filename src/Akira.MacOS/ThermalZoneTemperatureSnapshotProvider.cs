namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="ThermalZoneTemperatureSnapshot"/> from the system management controller. The
/// sensors have a key such as <c>TC0P</c> as their only name.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class ThermalZoneTemperatureSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<ThermalZoneTemperatureSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "AppleSMC";

    private protected override ThermalZoneTemperatureSnapshot[] Read(MacOSReader reader)
    {
        var sensors = reader.System.ReadSensors('T') ?? throw new SourceMissingException(SourceName);
        return [.. from sensor in sensors
                   // Sensors that this model does not have report zero or an impossible value.
                   where sensor.Value is > 0 and < 150
                   orderby sensor.Key
                   select new ThermalZoneTemperatureSnapshot
                   {
                       Active = true,
                       CurrentTemperature = (uint)((sensor.Value + 273.15) * 10),
                       InstanceName = sensor.Key,
                   }];
    }
}
