---
hide:
  - toc
---

# DisplayConfig.Mode

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Sources/DisplayConfig.cs)

```csharp
internal struct DisplayConfig.Mode
```

Native mode.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Adapter` | [`DisplayConfig.Luid`](DisplayConfig.md) | Native adapter ID. |
| `Id` | `uint` | Native mode ID. |
| `Source` | [`DisplayConfig.SourceMode`](DisplayConfig.md) | Desktop source mode union member. |
| `Target` | [`DisplayConfig.Signal`](DisplayConfig.md) | Display target signal union member. |
| `Type` | `uint` | Native type. |
