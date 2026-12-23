namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="NetworkAdapterConfigurationSnapshot"/>. Queries Win32_NetworkAdapterConfiguration.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class NetworkAdapterConfigurationSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<NetworkAdapterConfigurationSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_NetworkAdapterConfiguration";

    /// <inheritdoc />
    protected override NetworkAdapterConfigurationSnapshot Map(WmiRow row) => new()
    {
        ArpAlwaysSourceRoute = row.GetBoolean("ArpAlwaysSourceRoute"),
        ArpUseEtherSnap = row.GetBoolean("ArpUseEtherSNAP"),
        Caption = row.GetString("Caption"),
        DatabasePath = row.GetString("DatabasePath"),
        DeadGWDetectEnabled = row.GetBoolean("DeadGWDetectEnabled"),
        DefaultIPGateway = row.GetStringArray("DefaultIPGateway"),
        DefaultTos = row.GetByte("DefaultTOS"),
        DefaultTtl = row.GetByte("DefaultTTL"),
        Description = row.GetString("Description"),
        DhcpEnabled = row.GetBoolean("DHCPEnabled"),
        DhcpLeaseExpires = row.GetDateTime("DHCPLeaseExpires"),
        DhcpLeaseObtained = row.GetDateTime("DHCPLeaseObtained"),
        DhcpServer = row.GetString("DHCPServer"),
        DnsDomain = row.GetString("DNSDomain"),
        DnsDomainSuffixSearchOrder = row.GetStringArray("DNSDomainSuffixSearchOrder"),
        DnsEnabledForWinsResolution = row.GetBoolean("DNSEnabledForWINSResolution"),
        DnsHostName = row.GetString("DNSHostName"),
        DnsServerSearchOrder = row.GetStringArray("DNSServerSearchOrder"),
        DomainDnsRegistrationEnabled = row.GetBoolean("DomainDNSRegistrationEnabled"),
        ForwardBufferMemory = row.GetUInt32("ForwardBufferMemory"),
        FullDnsRegistrationEnabled = row.GetBoolean("FullDNSRegistrationEnabled"),
        GatewayCostMetric = row.GetUInt16Array("GatewayCostMetric"),
        IgmpLevel = row.GetEnum<IgmpLevel>("IGMPLevel"),
        Index = row.GetUInt32("Index"),
        InterfaceIndex = row.GetUInt32("InterfaceIndex"),
        IPAddress = row.GetStringArray("IPAddress"),
        IPConnectionMetric = row.GetUInt32("IPConnectionMetric"),
        IPEnabled = row.GetBoolean("IPEnabled"),
        IPFilterSecurityEnabled = row.GetBoolean("IPFilterSecurityEnabled"),
        IPPortSecurityEnabled = row.GetBoolean("IPPortSecurityEnabled"),
        IPSecPermitIPProtocols = row.GetStringArray("IPSecPermitIPProtocols"),
        IPSecPermitTcpPorts = row.GetStringArray("IPSecPermitTCPPorts"),
        IPSecPermitUdpPorts = row.GetStringArray("IPSecPermitUDPPorts"),
        IPSubnet = row.GetStringArray("IPSubnet"),
        IPUseZeroBroadcast = row.GetBoolean("IPUseZeroBroadcast"),
        IpxAddress = row.GetString("IPXAddress"),
        IpxEnabled = row.GetBoolean("IPXEnabled"),
        IpxFrameType = row.GetUInt32Array("IPXFrameType"),
        IpxMediaType = row.GetUInt32("IPXMediaType"),
        IpxNetworkNumber = row.GetStringArray("IPXNetworkNumber"),
        IpxVirtualNetNumber = row.GetString("IPXVirtualNetNumber"),
        KeepAliveInterval = row.GetUInt32("KeepAliveInterval"),
        KeepAliveTime = row.GetUInt32("KeepAliveTime"),
        MacAddress = row.GetString("MACAddress"),
        Mtu = row.GetUInt32("MTU"),
        NumForwardPackets = row.GetUInt32("NumForwardPackets"),
        PmtuBHDetectEnabled = row.GetBoolean("PMTUBHDetectEnabled"),
        PmtuDiscoveryEnabled = row.GetBoolean("PMTUDiscoveryEnabled"),
        ServiceName = row.GetString("ServiceName"),
        SettingId = row.GetString("SettingID"),
        TcpipNetbiosOptions = row.GetEnum<NetbiosOption>("TcpipNetbiosOptions"),
        TcpMaxConnectRetransmissions = row.GetUInt32("TcpMaxConnectRetransmissions"),
        TcpMaxDataRetransmissions = row.GetUInt32("TcpMaxDataRetransmissions"),
        TcpNumConnections = row.GetUInt32("TcpNumConnections"),
        TcpUseRfc1122UrgentPointer = row.GetBoolean("TcpUseRFC1122UrgentPointer"),
        TcpWindowSize = row.GetUInt16("TcpWindowSize"),
        WinsEnableLMHostsLookup = row.GetBoolean("WINSEnableLMHostsLookup"),
        WinsHostLookupFile = row.GetString("WINSHostLookupFile"),
        WinsPrimaryServer = row.GetString("WINSPrimaryServer"),
        WinsScopeId = row.GetString("WINSScopeID"),
        WinsSecondaryServer = row.GetString("WINSSecondaryServer"),
    };
}
