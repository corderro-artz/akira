---
hide:
  - toc
---

# DrmMode.Mode

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/DrmMode.cs)

```csharp
internal struct DrmMode.Mode
```

Native mode.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Clock` | `uint` | Native clock. |
| `Flags` | `uint` | Native flags. |
| `HDisplay` | `ushort` | Native hdisplay. |
| `HSkew` | `ushort` | Native hskew. |
| `HSyncEnd` | `ushort` | Native hsync end. |
| `HSyncStart` | `ushort` | Native hsync start. |
| `HTotal` | `ushort` | Native htotal. |
| `Name` | `byte*` | Native name. |
| `Type` | `uint` | Native type. |
| `VDisplay` | `ushort` | Native vdisplay. |
| `VRefresh` | `uint` | Native vrefresh. |
| `VScan` | `ushort` | Native vscan. |
| `VSyncEnd` | `ushort` | Native vsync end. |
| `VSyncStart` | `ushort` | Native vsync start. |
| `VTotal` | `ushort` | Native vtotal. |
