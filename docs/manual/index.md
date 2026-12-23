---
title: akira
---

# akira

**What a machine looks like right now, as one .NET object.**

Akira captures the hardware and software state of a machine: BIOS, processors, memory, disks, network,
services, processes and more. You get one immutable, typed object that converts to JSON, on Windows,
Linux and macOS. Use it for fleet inventory, diagnostics, change detection or telemetry.

```csharp
using Vaporsoft.Akira;
using Vaporsoft.Akira.Windows; // or .Linux, or .MacOS

MachineSnapshot snapshot = await new MachineSnapshotCollector().CollectAsync();

Console.WriteLine(snapshot.OperatingSystem?.Data?.Caption);
File.WriteAllText("machine.json", snapshot.ToJson());
```

## What you get

- **26 snapshot types** with more than 950 properties, named after the WMI classes they are modeled on.
- **The same types on every platform.** Units and codes do not change between Windows, Linux and macOS.
- **Only what is true.** A value that cannot be read is `null`, and the result says why. Nothing is guessed.
- **Direct reads.** Akira reads the sources of the system itself and never starts other programs, except to
  ask for elevated rights if you want that.
- **Native AOT** for the core, Linux and macOS packages.

## Where to go

<div class="grid cards" markdown>

-   :material-rocket-launch: **Get started**

    ---

    Install the package and collect your first snapshot.

    [First steps →](get-started.md)

-   :material-tune: **Guide**

    ---

    Choose what to collect, poll at an interval, ask for elevated rights, and handle secrets.

    [Choose what to collect →](guide/selection.md)

-   :material-monitor: **Platforms**

    ---

    Where each value comes from on Windows, Linux and macOS, and what needs root.

    [Compare the platforms →](platforms/index.md)

-   :material-book-open-variant: **Reference**

    ---

    Every public type, property and code.

    [Look it up →](reference/index.md)

-   :material-wrench: **Internals**

    ---

    How Akira works inside, for contributors, with its internal and private code.

    [Look inside →](internals/index.md)

</div>
