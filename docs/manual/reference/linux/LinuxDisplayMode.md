# LinuxDisplayMode

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/LinuxDisplayMode.cs)

```csharp
public sealed record LinuxDisplayMode
```

An active display signal mode read from DRM, not from the advertised mode list.

## Constructors

### LinuxDisplayMode(uint, uint, uint?, uint?, uint) { #linuxdisplaymode-uint-uint-uint-uint-uint }

```csharp
public LinuxDisplayMode(uint Width, uint Height, uint? RefreshNumerator, uint? RefreshDenominator, uint CrtcId)
```

**Parameters**

- `Width` - Signal width.
- `Height` - Signal height.
- `RefreshNumerator` - Refresh numerator, if known.
- `RefreshDenominator` - Refresh denominator, if known.
- `CrtcId` - Current scanout source ID.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CrtcId` | `uint` | Current scanout source ID. |
| `Height` | `uint` | Signal height. |
| `PreferredHeight` | `uint?` | Preferred signal height, only when DRM flags the mode as preferred. |
| `PreferredWidth` | `uint?` | Preferred signal width, only when DRM flags the mode as preferred. |
| `RefreshDenominator` | `uint?` | Refresh denominator, if known. |
| `RefreshNumerator` | `uint?` | Refresh numerator, if known. |
| `Width` | `uint` | Signal width. |
