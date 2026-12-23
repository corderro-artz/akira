# DisplayInfo

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/IMacOSSystem.cs)

```csharp
public sealed record DisplayInfo
```

A connected display.

## Constructors

### DisplayInfo(uint, uint, uint, uint, uint, double, bool, bool) { #displayinfo-uint-uint-uint-uint-uint-double-bool-bool }

```csharp
public DisplayInfo(uint Id, uint Vendor, uint Model, uint Width, uint Height, double RefreshRate, bool BuiltIn, bool Main)
```

**Parameters**

- `Id` - Display ID.
- `Vendor` - Manufacturer, as a number that stands for three letters.
- `Model` - Model number.
- `Width` - Width in pixels.
- `Height` - Height in pixels.
- `RefreshRate` - Refresh rate in hertz, or 0 if the display has no fixed one.
- `BuiltIn` - Whether it is part of the machine.
- `Main` - Whether it shows the menu bar.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BuiltIn` | `bool` | Whether it is part of the machine. |
| `Height` | `uint` | Height in pixels. |
| `Id` | `uint` | Display ID. |
| `Main` | `bool` | Whether it shows the menu bar. |
| `Model` | `uint` | Model number. |
| `RefreshRate` | `double` | Refresh rate in hertz, or 0 if the display has no fixed one. |
| `Vendor` | `uint` | Manufacturer, as a number that stands for three letters. |
| `Width` | `uint` | Width in pixels. |
