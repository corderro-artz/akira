---
hide:
  - toc
---

# ServiceSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/ServiceSnapshot.cs)

```csharp
public sealed class ServiceSnapshot
```

Snapshot of a Windows service. Maps to Win32_Service.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AcceptPause` | `bool?` | Whether the service can be paused. |
| `AcceptStop` | `bool?` | Whether the service can be stopped. |
| `Caption` | `string?` | Short description of the service. |
| `CheckPoint` | `uint?` | Value the service increments periodically during long operations. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `DelayedAutoStart` | `bool?` | Whether the service has a delayed automatic start. |
| `Description` | `string?` | Description of the service. |
| `DesktopInteract` | `bool?` | Whether the service can interact with the desktop. |
| `DisplayName` | `string?` | Display name of the service. |
| `ErrorControl` | `string?` | Severity of the error if the service fails to start ("Normal", "Severe", etc.). |
| `ExitCode` | `uint?` | Windows error code from the last service start attempt. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `Name` | `string?` | Unique identifier of the service. |
| `PathName` | `string?` | Fully qualified path to the service binary file. |
| `ProcessId` | `uint?` | Process identifier of the service. |
| `ServiceSpecificExitCode` | `uint?` | Service-specific error code. |
| `ServiceType` | `string?` | Type of service ("Kernel Driver", "Own Process", "Share Process", etc.). |
| `Started` | `bool?` | Whether the service is started. |
| `StartMode` | `string?` | Start mode of the Windows base service ("Auto", "Manual", "Disabled"). |
| `StartName` | `string?` | Account name the service runs under. |
| `State` | `string?` | Current state of the service ("Running", "Stopped", etc.). |
| `Status` | `string?` | Current status of the object. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TagId` | `uint?` | Unique tag value for the service in its load order group. |
| `WaitHint` | `uint?` | Estimated time in milliseconds for a pending operation. |
