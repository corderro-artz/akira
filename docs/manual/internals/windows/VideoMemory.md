# VideoMemory

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Sources/VideoMemory.cs)

```csharp
internal static class VideoMemory
```

Reads the memory size that a graphics driver stores in the registry. WMI has it only as a 32-bit number, which cannot hold 4 GB.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LimitOfWmi = 4293918720` | `uint` | The smallest size that can stand for 4 GB or more. Drivers do not report that to WMI in the same way, but never as less than this. |

## Methods

### BelowLimit(uint?) { #belowlimit-uint }

```csharp
public static uint? BelowLimit(uint? size)
```

Returns the size that WMI reports, or `null` if it is only the limit.

**Parameters**

- `size` - The size that WMI reports.

**Returns**

The size, or `null`.

### Read(string) { #read-string }

```csharp
public static ulong? Read(string deviceId)
```

Returns the size in bytes, or `null` if the driver does not store it.

**Parameters**

- `deviceId` - The Plug and Play device ID of the adapter.

**Returns**

The size, or `null`.
