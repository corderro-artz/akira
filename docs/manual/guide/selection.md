# Choose what to collect

Set `Types` to collect only some snapshot types. The others are not read, and are `null` in the snapshot.
Combine types and categories with `|`:

```csharp
var collector = new MachineSnapshotCollector(new()
{
    Types = SnapshotTypes.Storage | SnapshotTypes.Processors,
});
```

The default is `SnapshotTypes.All`.

## Categories

Each type has the name of its `MachineSnapshot` property and is in one category:

| Category | Types |
| --- | --- |
| `Hardware` | `BaseBoard`, `Bios`, `ComputerSystem`, `ComputerSystemProduct`, `PhysicalMemory`, `Processors`, `VideoControllers` |
| `Sensors` | `Batteries`, `Fans`, `ThermalZones` |
| `Storage` | `DiskDrives`, `DiskPartitions`, `LogicalDisks`, `Volumes` |
| `Network` | `NetworkAdapters`, `NetworkAdapterConfigurations` |
| `Peripherals` | `DesktopMonitors`, `Printers`, `SoundDevices` |
| `System` | `EnvironmentVariables`, `OperatingSystem`, `TimeZone`, `UserAccounts` |
| `Software` | `Processes`, `Services`, `StartupCommands` |

`MachineSnapshot.Domain` comes from `ComputerSystem`, so it is `null` if that type is not selected.

## Speed

Select only what you need, above all when you [poll](polling.md). Types are collected at the same time, so
a snapshot takes about as long as its slowest type.

- **On Windows**, WMI decides the speed. `Processes`, `Services`, `NetworkAdapters` and `Printers` are the
  slowest types, at a few hundred milliseconds each. `Processors` takes 0.2 seconds, because the load is
  measured for that long.
- **On Linux**, a complete snapshot of a small machine takes about 20 milliseconds.
