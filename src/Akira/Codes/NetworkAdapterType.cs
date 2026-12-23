namespace Vaporsoft.Akira;

/// <summary>The network technology of an adapter.</summary>
public enum NetworkAdapterType
{
    /// <summary>Ethernet (802.3). Windows also reports it for most wireless adapters.</summary>
    Ethernet = 0,

    /// <summary>Token Ring (802.5).</summary>
    TokenRing = 1,

    /// <summary>Fiber Distributed Data Interface.</summary>
    Fddi = 2,

    /// <summary>A wide area network.</summary>
    Wan = 3,

    /// <summary>LocalTalk.</summary>
    LocalTalk = 4,

    /// <summary>Ethernet with the DIX header format.</summary>
    EthernetDix = 5,

    /// <summary>ARCNET.</summary>
    Arcnet = 6,

    /// <summary>ARCNET (878.2).</summary>
    Arcnet8782 = 7,

    /// <summary>Asynchronous Transfer Mode.</summary>
    Atm = 8,

    /// <summary>A wireless network.</summary>
    Wireless = 9,

    /// <summary>A wireless network over infrared light.</summary>
    InfraredWireless = 10,

    /// <summary>Broadcast PC architecture.</summary>
    Bpc = 11,

    /// <summary>A connection-oriented wide area network.</summary>
    CoWan = 12,

    /// <summary>FireWire (IEEE 1394).</summary>
    Firewire = 13,
}
