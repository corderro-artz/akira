---
hide:
  - toc
---

# MachineSnapshotOptions

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/MachineSnapshotOptions.cs)

```csharp
public sealed class MachineSnapshotOptions
```

Controls what a [`MachineSnapshot`](MachineSnapshot.md) includes: which types, values that often hold secrets, such as passwords and access tokens, and values that need administrator or root rights. What is left out is `null`.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IncludeEnvironmentValues` | `bool` | Whether to include the values of environment variables. Names are always included. Default: `false`. |
| `IncludeProcessCommandLines` | `bool` | Whether to include the full command line of each process. Default: `false`. |
| `RequestElevation` | `bool` | Whether to ask the user for administrator or root rights to read protected values, such as serial numbers on Linux. A second, short-lived process reads them, and this one keeps the user's rights. If the user declines, or there is nobody to ask, the values are left out. Needs a call to [`IMachineSnapshotCollector.TryRunHelperAsync`](IMachineSnapshotCollector.md#tryrunhelperasync-cancellationtoken), and cannot be used with [`IMachineSnapshotCollector.PollAsync`](IMachineSnapshotCollector.md#pollasync-timespan-cancellationtoken). Default: `false`. |
| `Types` | [`SnapshotTypes`](SnapshotTypes.md) | The snapshot types to collect. The others are not read. Default: [`SnapshotTypes.All`](SnapshotTypes.md#values). |
