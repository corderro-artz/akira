# ProcessUsage

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/IMacOSSystem.cs)

```csharp
public sealed record ProcessUsage
```

The resources a process uses.

## Constructors

### ProcessUsage(uint, uint, uint, ulong, ulong, TimeSpan, TimeSpan, uint?) { #processusage-uint-uint-uint-ulong-ulong-timespan-timespan-uint }

```csharp
public ProcessUsage(uint Threads, uint Priority, uint PageFaults, ulong VirtualSize, ulong ResidentSize, TimeSpan UserTime, TimeSpan KernelTime, uint? OpenFiles)
```

**Parameters**

- `Threads` - Number of threads.
- `Priority` - Priority of the process.
- `PageFaults` - Number of page faults.
- `VirtualSize` - Address space in bytes.
- `ResidentSize` - Physical memory in bytes.
- `UserTime` - Processor time in the program.
- `KernelTime` - Processor time in the kernel.
- `OpenFiles` - Number of open files, or `null` if it cannot be read.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `KernelTime` | `TimeSpan` | Processor time in the kernel. |
| `OpenFiles` | `uint?` | Number of open files, or `null` if it cannot be read. |
| `PageFaults` | `uint` | Number of page faults. |
| `Priority` | `uint` | Priority of the process. |
| `ResidentSize` | `ulong` | Physical memory in bytes. |
| `Threads` | `uint` | Number of threads. |
| `UserTime` | `TimeSpan` | Processor time in the program. |
| `VirtualSize` | `ulong` | Address space in bytes. |
