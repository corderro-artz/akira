# DisplayConfig.Header

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Sources/DisplayConfig.cs)

```csharp
private readonly record struct DisplayConfig.Header
```

Native request header.

## Constructors

### Header(uint, uint, Luid, uint) { #header-uint-uint-luid-uint }

```csharp
public Header(uint Type, uint Size, DisplayConfig.Luid Adapter, uint Id)
```

**Parameters**

- `Type` - Request type.
- `Size` - Request size in bytes.
- `Adapter` - Target adapter.
- `Id` - Target ID.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Adapter` | [`DisplayConfig.Luid`](DisplayConfig.md) | Target adapter. |
| `Id` | `uint` | Target ID. |
| `Size` | `uint` | Request size in bytes. |
| `Type` | `uint` | Request type. |
