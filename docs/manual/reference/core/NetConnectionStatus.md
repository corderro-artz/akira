---
hide:
  - toc
---

# NetConnectionStatus

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/NetConnectionStatus.cs)

```csharp
public enum NetConnectionStatus
```

The state of a network connection.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Disconnected` | Not connected. |
| `1` | `Connecting` | Connecting. |
| `2` | `Connected` | Connected. |
| `3` | `Disconnecting` | Disconnecting. |
| `4` | `HardwareNotPresent` | The network adapter is missing. |
| `5` | `HardwareDisabled` | The network adapter is disabled. |
| `6` | `HardwareMalfunction` | The network adapter does not work. |
| `7` | `MediaDisconnected` | The cable is not connected, or there is no wireless network. |
| `8` | `Authenticating` | Signing in to the network. |
| `9` | `AuthenticationSucceeded` | Signed in to the network. |
| `10` | `AuthenticationFailed` | The network refused the sign-in. |
| `11` | `InvalidAddress` | The address is not valid. |
| `12` | `CredentialsRequired` | The network needs a user name and password. |
