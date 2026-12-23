namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ThermalZoneSnapshot"/>. Queries MSAcpi_ThermalZoneTemperature from root\WMI.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class ThermalZoneSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<ThermalZoneSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiNamespace => @"root\WMI";

    /// <inheritdoc />
    protected override string WmiClassName => "MSAcpi_ThermalZoneTemperature";

    /// <inheritdoc />
    protected override ThermalZoneSnapshot Map(WmiRow row) => new()
    {
        Active = row.GetBoolean("Active"),
        ActiveTripPoint = row.GetUInt32Array("ActiveTripPoint"),
        ActiveTripPointCount = row.GetUInt32("ActiveTripPointCount"),
        CriticalTripPoint = row.GetUInt32("CriticalTripPoint"),
        CurrentTemperature = row.GetUInt32("CurrentTemperature"),
        InstanceName = row.GetString("InstanceName"),
        PassiveTripPoint = row.GetUInt32("PassiveTripPoint"),
        SamplingPeriod = row.GetUInt32("SamplingPeriod"),
        ThermalConstant1 = row.GetUInt32("ThermalConstant1"),
        ThermalConstant2 = row.GetUInt32("ThermalConstant2"),
        ThermalStamp = row.GetUInt32("ThermalStamp"),
    };
}
