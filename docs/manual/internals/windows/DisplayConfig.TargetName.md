---
hide:
  - toc
---

# DisplayConfig.TargetName

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Sources/DisplayConfig.cs)

```csharp
private struct DisplayConfig.TargetName
```

Native target name.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ConnectorInstance` | `uint` | Native connector instance. |
| `EdidManufacturer` | `ushort` | Native edid manufacturer. |
| `EdidProduct` | `ushort` | Native edid product. |
| `Flags` | `uint` | Native flags. |
| `Header` | [`DisplayConfig.Header`](DisplayConfig.md) | Native request header. |
| `Name` | `char*` | Native name. |
| `OutputTechnology` | `uint` | Native output technology. |
| `Path` | `char*` | Native path. |
