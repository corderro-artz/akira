# ProcessorLoad

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Sources/ProcessorLoad.cs)

```csharp
internal static class ProcessorLoad
```

Measures the load of all processors together. The LoadPercentage of Win32_Processor takes a second, and is often far too high.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Window` | `TimeSpan` | How long to measure. The times advance in steps of about 16 ms, so a much shorter window would be inaccurate. |

## Methods

### Between((long Idle, long Total), (long Idle, long Total)) { #between-long-idle-long-total-long-idle-long-total }

```csharp
public static ushort? Between((long Idle, long Total) before, (long Idle, long Total) after)
```

Calculates the load between two readings of the processor times.

**Parameters**

- `before` - The first reading.
- `after` - The second reading.

**Returns**

The load in percent, or `null` if no time has passed.

### Measure() { #measure }

```csharp
public static ushort? Measure()
```

Measures the load, which blocks for the length of the window.

**Returns**

The load in percent, or `null` if it cannot be measured.

### ReadTimes() { #readtimes }

```csharp
private static (long Idle, long Total) ReadTimes()
```

Reads how long the processors have been idle, and have run in total.

**Returns**

The times, in units of 100 ns.
