namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="NetworkAdapterSnapshot"/>. Queries Win32_NetworkAdapter.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class NetworkAdapterSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<NetworkAdapterSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_NetworkAdapter";

    /// <inheritdoc />
    protected override NetworkAdapterSnapshot Map(WmiRow row) => new()
    {
        AdapterType = row.GetString("AdapterType"),
        AdapterTypeId = row.GetEnum<NetworkAdapterType>("AdapterTypeId"),
        AutoSense = row.GetBoolean("AutoSense"),
        Availability = row.GetEnum<Availability>("Availability"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        Guid = row.GetString("GUID"),
        Index = row.GetUInt32("Index"),
        InstallDate = row.GetDateTime("InstallDate"),
        Installed = row.GetBoolean("Installed"),
        InterfaceIndex = row.GetUInt32("InterfaceIndex"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MacAddress = row.GetString("MACAddress"),
        Manufacturer = row.GetString("Manufacturer"),
        MaxNumberControlled = row.GetUInt32("MaxNumberControlled"),
        MaxSpeed = row.GetUInt64("MaxSpeed"),
        Name = row.GetString("Name"),
        NetConnectionId = row.GetString("NetConnectionID"),
        NetConnectionStatus = row.GetEnum<NetConnectionStatus>("NetConnectionStatus"),
        NetEnabled = row.GetBoolean("NetEnabled"),
        NetworkAddresses = row.GetStringArray("NetworkAddresses"),
        PermanentAddress = row.GetString("PermanentAddress"),
        PhysicalAdapter = row.GetBoolean("PhysicalAdapter"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ProductName = row.GetString("ProductName"),
        ServiceName = row.GetString("ServiceName"),
        Speed = row.GetUInt64("Speed"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        TimeOfLastReset = row.GetDateTime("TimeOfLastReset"),
    };
}
