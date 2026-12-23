[![Vaporsoft](https://raw.githubusercontent.com/corderro-artz/akira/main/icons/vaporsoft-logo.svg)](https://www.vaporsoft.dev)
[![Akira](https://raw.githubusercontent.com/corderro-artz/akira/main/icons/akira-icon.svg)](https://github.com/corderro-artz/akira)

# Akira

**What a machine looks like right now, as one .NET object.**

Akira captures the hardware and software state of a machine on Windows, Linux and macOS: BIOS, processors, memory, disks, network, services, processes and more. You get one immutable, typed object that converts to JSON. Use it for fleet inventory, diagnostics, change detection or telemetry.

[![CI](https://github.com/corderro-artz/akira/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/corderro-artz/akira/actions/workflows/ci.yml)

[![Release](https://img.shields.io/github/v/release/corderro-artz/akira?include_prereleases&label=release)](https://github.com/corderro-artz/akira/releases)
[![License](https://img.shields.io/github/license/corderro-artz/akira)](https://github.com/corderro-artz/akira/blob/main/LICENSE)
[![NuGet](https://img.shields.io/nuget/vpre/Vaporsoft.Akira?label=nuget)](https://www.nuget.org/packages/Vaporsoft.Akira)

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512bd4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-windows%20%7C%20linux%20%7C%20macOS-lightgrey)](https://github.com/corderro-artz/akira)

## Quick start

Add the package of each platform your application runs on. It needs .NET 10 or later.

```bash
dotnet add package Vaporsoft.Akira.Windows --prerelease
dotnet add package Vaporsoft.Akira.Linux --prerelease
dotnet add package Vaporsoft.Akira.MacOS --prerelease
```

```csharp
using Vaporsoft.Akira;
using Vaporsoft.Akira.Windows; // or .Linux, or .MacOS

MachineSnapshot snapshot = await new MachineSnapshotCollector().CollectAsync();

if (snapshot.Processors is { Success: true } processors)
{
    foreach (var cpu in processors.Data)
        Console.WriteLine($"{cpu.Name}: {cpu.NumberOfCores} cores, {cpu.LoadPercentage} % load");
}

File.WriteAllText("machine.json", snapshot.ToJson());
```

Collect only what you need, once or at an interval:

```csharp
var collector = new MachineSnapshotCollector(new() { Types = SnapshotTypes.Processes });

await foreach (var current in collector.PollAsync(TimeSpan.FromSeconds(2), cancellationToken))
    Console.WriteLine(current.Processes?.Data?.Length);
```

## What you get

- **26 snapshot types** with more than 950 properties, named after the WMI classes they are modeled on.
- **The same types on every platform.** Units and codes do not change between Windows, Linux and macOS.
- **Only what is true.** A value that cannot be read is `null`, and the result says why. Nothing is guessed.
- **Direct reads.** Akira reads the sources of the system itself and never starts other programs, except to ask for elevated rights if you want that.
- **Secrets stay out.** The values of environment variables and command lines are left out unless you ask for them.

| Package | Contains | Native AOT |
| --- | --- | --- |
| [Vaporsoft.Akira](https://www.nuget.org/packages/Vaporsoft.Akira) | The snapshot types and their JSON conversion, without dependencies | Yes |
| [Vaporsoft.Akira.Windows](https://www.nuget.org/packages/Vaporsoft.Akira.Windows) | Providers that read WMI | No, because `System.Management` needs built-in COM |
| [Vaporsoft.Akira.Linux](https://www.nuget.org/packages/Vaporsoft.Akira.Linux) | Providers that read `/proc`, `/sys` and `/etc` | Yes |
| [Vaporsoft.Akira.MacOS](https://www.nuget.org/packages/Vaporsoft.Akira.MacOS) | Providers that read IOKit and `sysctl` | Yes |

## Documentation

| | |
| --- | --- |
| [Get started](https://www.vaporsoft.dev/akira/docs/get-started/) | Install Akira and collect a snapshot |
| [Read the results](https://www.vaporsoft.dev/akira/docs/guide/results/) | Failures, missing values, units and codes |
| [Choose what to collect](https://www.vaporsoft.dev/akira/docs/guide/selection/) | Types, categories and speed |
| [Poll at an interval](https://www.vaporsoft.dev/akira/docs/guide/polling/) | Snapshots for telemetry |
| [Ask for elevated rights](https://www.vaporsoft.dev/akira/docs/guide/elevation/) | Serial numbers and other protected values |
| [Protect secrets](https://www.vaporsoft.dev/akira/docs/guide/secrets/) | Environment variables and command lines |
| [Platforms](https://www.vaporsoft.dev/akira/docs/platforms/) | Where each value comes from |
| [Reference](https://www.vaporsoft.dev/akira/docs/reference/) | Every public type, property and code |
| [Internals](https://www.vaporsoft.dev/akira/docs/internals/) | How Akira works inside, for contributors |

The [changelog](https://github.com/corderro-artz/akira/blob/main/CHANGELOG.md) lists what changed in each version.

## How it works

![An application calls ISnapshotProvider.GetSnapshotAsync, which runs the Windows, Linux or macOS provider. Its result goes into SnapshotResult, MachineSnapshot and AkiraJsonContext.](https://raw.githubusercontent.com/corderro-artz/akira/main/docs/diagrams/data-flow-dark.svg)

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](https://github.com/corderro-artz/akira/blob/main/CONTRIBUTING.md) for how to build, test and submit a change, and [issues](https://github.com/corderro-artz/akira/issues) to report a problem.

---

Copyright © 2026 [Corderro Artz](https://github.com/corderro-artz) / [Vaporsoft](https://www.vaporsoft.dev).
