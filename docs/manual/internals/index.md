# Internals

How Akira works, for contributors. The packages in the menu list the internal and private code with its
documentation. To change something, read
[CONTRIBUTING.md](https://github.com/corderro-artz/akira/blob/main/CONTRIBUTING.md) first.

## How a snapshot is made

1. `MachineSnapshotCollector` in a platform package lists the providers of its platform.
2. [`MachineSnapshotCollectorBase`](core/MachineSnapshotCollectorBase.md) runs the selected ones at the same
   time and adds the metadata. Selection, polling and elevation are here, once for all platforms.
3. Each provider reads one type and returns a `SnapshotResult<T>`.
4. If the user has to be asked for elevated rights, [`ElevatedHelper`](core/ElevatedHelper.md) starts the
   application a second time and receives the protected types through a pipe.

## Where the code is

| Folder | Contents |
| --- | --- |
| `src/Akira` | The collector base, options and results. `Snapshots` has the types, and `Codes` their enums |
| `src/Akira.Windows` | The base classes for WMI providers. `Providers` has one for each type |
| `src/Akira.Linux`, `src/Akira.MacOS` | The same for the other platforms. `Sources` reads what several providers need |
| `src/Shared` | Files that are compiled into both the Linux and the macOS package |

## Providers

A provider only maps values. Its base class runs it, measures the time, and turns exceptions into results.

=== "Windows"

    ```csharp
    public sealed class FanSnapshotProvider(IWmiQueryExecutor? executor = null)
        : WmiCollectionSnapshotProvider<FanSnapshot>(executor)
    {
        protected override string WmiClassName => "Win32_Fan";

        protected override FanSnapshot Map(WmiRow row) => new()
        {
            Name = row.GetString("Name"),
            DesiredSpeed = row.GetUInt64("DesiredSpeed"),
        };
    }
    ```

=== "Linux and macOS"

    ```csharp
    public sealed class TimeZoneSnapshotProvider(ILinuxSystem? system = null)
        : LinuxSnapshotProvider<TimeZoneSnapshot>(system)
    {
        protected override string SourceName => "/etc/localtime";

        private protected override TimeZoneSnapshot Read(LinuxReader reader) =>
            TimeZones.Describe(reader.TimeZone);
    }
    ```

All access to the system goes through `IWmiQueryExecutor`, `ILinuxSystem` or `IMacOSSystem`, so tests
replace it with a fake. Your own providers can use the WMI base classes too.
