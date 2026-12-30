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
| `Active` | `bool?` | Whether the online display is drawable. |
| `BuiltIn` | `bool` | Whether it is part of the machine. |
| `Height` | `uint` | Height in pixels. |
| `Id` | `uint` | Display ID. |
| `LogicalHeight` | `uint?` | Height in desktop coordinates. |
| `LogicalWidth` | `uint?` | Width in desktop coordinates. |
| `Main` | `bool` | Whether it shows the menu bar. |
| `Mirrored` | `bool?` | Whether the display participates in a mirror set. |
| `MirrorSource` | `uint?` | The mirror source, or null when unknown or not a mirror target. |
| `Model` | `uint` | Model number. |
| `RefreshRate` | `double` | Refresh rate in hertz, or 0 if the display has no fixed one. |
| `Rotation` | `int?` | Display rotation in degrees. |
| `Vendor` | `uint` | Manufacturer, as a number that stands for three letters. |
| `Width` | `uint` | Width in pixels. |
| `X` | `int?` | Desktop bounds left position. |
| `Y` | `int?` | Desktop bounds top position. |
