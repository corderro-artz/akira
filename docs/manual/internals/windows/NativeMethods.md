# NativeMethods

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Sources/NativeMethods.cs)

```csharp
internal static class NativeMethods
```

Functions of Windows.

## Methods

### GetSystemTimes(out long, out long, out long) { #getsystemtimes-out-long-out-long-out-long }

```csharp
public static bool GetSystemTimes(out long idle, out long kernel, out long user)
```

Reads the times of all processors since Windows started, in units of 100 ns.

**Parameters**

- `idle` - The time without work.
- `kernel` - The time in the kernel, which includes the idle time.
- `user` - The time in programs.

**Returns**

Whether the times could be read.
