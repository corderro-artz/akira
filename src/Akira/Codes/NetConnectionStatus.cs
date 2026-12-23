namespace Vaporsoft.Akira;

/// <summary>The state of a network connection.</summary>
public enum NetConnectionStatus
{
    /// <summary>Not connected.</summary>
    Disconnected = 0,

    /// <summary>Connecting.</summary>
    Connecting = 1,

    /// <summary>Connected.</summary>
    Connected = 2,

    /// <summary>Disconnecting.</summary>
    Disconnecting = 3,

    /// <summary>The network adapter is missing.</summary>
    HardwareNotPresent = 4,

    /// <summary>The network adapter is disabled.</summary>
    HardwareDisabled = 5,

    /// <summary>The network adapter does not work.</summary>
    HardwareMalfunction = 6,

    /// <summary>The cable is not connected, or there is no wireless network.</summary>
    MediaDisconnected = 7,

    /// <summary>Signing in to the network.</summary>
    Authenticating = 8,

    /// <summary>Signed in to the network.</summary>
    AuthenticationSucceeded = 9,

    /// <summary>The network refused the sign-in.</summary>
    AuthenticationFailed = 10,

    /// <summary>The address is not valid.</summary>
    InvalidAddress = 11,

    /// <summary>The network needs a user name and password.</summary>
    CredentialsRequired = 12,
}
