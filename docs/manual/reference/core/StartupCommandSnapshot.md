---
hide:
  - toc
---

# StartupCommandSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/StartupCommandSnapshot.cs)

```csharp
public sealed class StartupCommandSnapshot
```

Snapshot of a startup command. Maps to Win32_StartupCommand.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Caption` | `string?` | Short description of the startup command. |
| `Command` | `string?` | Command run by the startup command. |
| `Description` | `string?` | Description of the startup command. |
| `Location` | `string?` | Location of the startup command (e.g. registry key or startup folder). |
| `Name` | `string?` | Name of the startup command. |
| `SettingId` | `string?` | Identifier for this configuration setting. |
| `User` | `string?` | User name for whom this startup command runs. |
| `UserSid` | `string?` | SID of the user for whom this startup command runs. |
