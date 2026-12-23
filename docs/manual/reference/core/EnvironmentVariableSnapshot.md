---
hide:
  - toc
---

# EnvironmentVariableSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/EnvironmentVariableSnapshot.cs)

```csharp
public sealed class EnvironmentVariableSnapshot
```

Snapshot of an environment variable. Maps to Win32_Environment.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Caption` | `string?` | Short description of the environment variable. |
| `Description` | `string?` | Description of the environment variable. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `Name` | `string?` | Character string that names the environment variable. |
| `Status` | `string?` | Current status of the object. |
| `SystemVariable` | `bool?` | Whether the variable is a system variable (true) or user variable (false). |
| `UserName` | `string?` | User that the variable belongs to. |
| `VariableValue` | `string?` | Value of the environment variable. |
