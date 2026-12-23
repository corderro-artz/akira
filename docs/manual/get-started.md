# Get started

Akira needs .NET 10 or later.

## Install

Add the package of each platform your application runs on:

=== "Windows"

    ```bash
    dotnet add package Vaporsoft.Akira.Windows --prerelease
    ```

=== "Linux"

    ```bash
    dotnet add package Vaporsoft.Akira.Linux --prerelease
    ```

=== "macOS"

    ```bash
    dotnet add package Vaporsoft.Akira.MacOS --prerelease
    ```

Each brings in `Vaporsoft.Akira`, which has the snapshot types and no dependencies. An application that
only reads snapshots from another machine needs nothing else.

## Collect a snapshot

```csharp
using Vaporsoft.Akira;
using Vaporsoft.Akira.Windows; // or .Linux, or .MacOS

var collector = new MachineSnapshotCollector();
MachineSnapshot snapshot = await collector.CollectAsync();
```

Every package has a `MachineSnapshotCollector` that works the same way. By default it collects all 26
types at the same time. Create one collector and reuse it.

## Read the result

Each type is a [`SnapshotResult<T>`](reference/core/SnapshotResult.md), because it can fail without
stopping the others:

```csharp
if (snapshot.Processors is { Success: true } processors)
{
    foreach (var cpu in processors.Data)
        Console.WriteLine($"{cpu.Name}: {cpu.NumberOfCores} cores, {cpu.LoadPercentage} % load");
}
```

[More about results →](guide/results.md)

## Collect a single type

Every type has a provider that works without a collector:

```csharp
SnapshotResult<ProcessorSnapshot[]> result = await new ProcessorSnapshotProvider().GetSnapshotAsync();
```

To collect a few types, [select them](guide/selection.md) instead.

## Support several platforms

The three packages can be used in one application. Choose the collector when it starts:

```csharp
IMachineSnapshotCollector collector =
    OperatingSystem.IsWindows() ? new Vaporsoft.Akira.Windows.MachineSnapshotCollector() :
    OperatingSystem.IsMacOS() ? new Vaporsoft.Akira.MacOS.MachineSnapshotCollector() :
    new Vaporsoft.Akira.Linux.MachineSnapshotCollector();
```
