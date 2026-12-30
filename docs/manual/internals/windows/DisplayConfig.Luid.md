# DisplayConfig.Luid

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Sources/DisplayConfig.cs)

```csharp
internal readonly record struct DisplayConfig.Luid
```

Native locally unique identifier.

## Constructors

### Luid(uint, int) { #luid-uint-int }

```csharp
public Luid(uint Low, int High)
```

**Parameters**

- `Low` - Low DWORD.
- `High` - High DWORD.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `High` | `int` | High DWORD. |
| `Low` | `uint` | Low DWORD. |
