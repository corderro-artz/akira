# Read the results

Every property of [`MachineSnapshot`](../reference/core/MachineSnapshot.md) that holds data is a
[`SnapshotResult<T>`](../reference/core/SnapshotResult.md). It says whether the type could be read, where
it came from and how long it took.

```csharp
var result = snapshot.Fans;

if (result is null)
    Console.WriteLine("Not selected.");
else if (result.Success)
    Console.WriteLine($"{result.Data.Length} fans, in {result.DurationMs:F0} ms from {result.Source}");
else if (!result.IsSupported)
    Console.WriteLine("This machine has no such sensors.");
else
    Console.WriteLine($"Failed: {result.Error}");
```

| Property | Meaning |
| --- | --- |
| `Success` | `Data` is set. Otherwise `Error` is. The compiler knows this, so `Data` needs no `!` |
| `IsSupported` | `false` if the platform or machine does not have what the type describes |
| `IsPartial` | Some values could not be read. `Warnings` says which |

## Missing values

A value that Akira cannot read is `null`. It is never replaced with a default or an estimate. The reason
can be that:

- the platform has no such value, such as a Windows service type on Linux
- the hardware does not report it
- the current user may not read it, which `Warnings` or `Error` tells you. See
  [Ask for elevated rights](elevation.md)

## Units and codes

- Sizes are in **bytes**.
- Codes are **enums**, such as [`PrinterStatus`](../reference/core/PrinterStatus.md). A code without a name is
  kept as its number.
- The summary of each property states any other unit.

## Errors

A provider does not throw if it cannot read something. The error is in its result, and the other types are
not affected. Only cancelling the token throws, as `OperationCanceledException`.
