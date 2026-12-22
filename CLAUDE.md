# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Restore dependencies
dotnet restore

# Build (warnings treated as errors)
dotnet build --configuration Release -warnaserror

# Run all tests
dotnet test --configuration Release

# Run a single test project
dotnet test tests/Akira.Tests --configuration Release
dotnet test tests/Akira.Tests.Windows --configuration Release
dotnet test tests/Akira.Tests.Linux --configuration Release
dotnet test tests/Akira.Tests.MacOS --configuration Release

# Run a specific test by name filter
dotnet test tests/Akira.Tests.Windows --configuration Release --filter "DisplayName~ProcessorSnapshot"

# Pack NuGet packages
dotnet pack --configuration Release --no-build --output artifacts

# Check formatting (runs in CI)
dotnet format --verify-no-changes

# Verify README diagrams (runs in CI); edit docs/diagrams/*.mmd, never the SVGs, then run build.mjs
node docs/diagrams/check.mjs
```

> The whole solution builds on any OS, but running `Akira.Tests.Windows` requires Windows (it uses WMI). The other test projects run on any OS (`net10.0`). `Akira.Tests.Linux` and `Akira.Tests.MacOS` each have one test that reads the real machine and only checks something on that OS.

## Architecture

### Project layout

```
src/
  Akira/            Core library — DTOs, ISnapshotProvider<T>, SnapshotResult<T>, MachineSnapshot, AkiraJsonContext  (net10.0, zero dependencies)
  Akira.Windows/    WMI-based providers, MachineSnapshotCollector  (net10.0-windows, depends on System.Management)
  Akira.Linux/      procfs/sysfs providers, MachineSnapshotCollector  (net10.0, AOT-compatible, depends only on Akira)
  Akira.MacOS/      IOKit/sysctl providers, MachineSnapshotCollector  (net10.0, AOT-compatible, depends only on Akira)
  Shared/           Internal source files compiled into both Akira.Linux and Akira.MacOS
tests/
  Akira.Tests/              Core DTO and JSON serialization tests  (net10.0)
  Akira.Tests.Linux/        Linux provider tests using FakeLinuxSystem  (net10.0)
  Akira.Tests.MacOS/        macOS provider tests using FakeMacOSSystem  (net10.0)
  Akira.Tests.Windows/      Windows provider tests using FakeWmiQueryExecutor  (net10.0-windows)
```

Project and folder names are `Akira.*`, but namespaces and package IDs are `Vaporsoft.Akira.*`.

### Core abstractions (src/Akira/)

- **`ISnapshotProvider<TSnapshot>`** — single async method `GetSnapshotAsync()` that all providers implement.
- **`IMachineSnapshotCollector`** — what each platform package implements to collect a `MachineSnapshot`, once (`CollectAsync`) or at an interval (`PollAsync`).
- **`SnapshotTypes`** — flags for `MachineSnapshotOptions.Types`, which selects what is collected. Each type is named after its `MachineSnapshot` property and is in exactly one category, grouped by subject and not by how often it changes. Moving a type to another category silently changes what applications collect, so treat it as a breaking change. The numbers are part of the public API, so give a new type the next free bit.
- **`SnapshotResult<T>`** — immutable result wrapper. Create via factory methods: `Ok(data, source, durationMs, warnings)`, `Fail(source, error, durationMs)`, `Unsupported(source, error, durationMs)`.
- **`MachineSnapshot`** — sealed aggregate envelope holding one `SnapshotResult<T>` per snapshot type plus machine identification metadata.
- **`MachineSnapshotCollectorBase`** — runs all providers concurrently, adds the metadata, and merges in what the elevated helper collected. It also applies the selection and does the polling, so the platform packages need no code for either. Each platform only lists its providers: all of them in `CreateProviders`, and in `CreateProtectedProviders` those that return more as administrator or root.
- **`ElevatedHelper`** (internal) — starts the application a second time through UAC, `sudo`, `pkexec` or the macOS password dialog, and receives a `MachineSnapshot` over a named pipe. The helper gets its options from its arguments, so an option that affects a protected provider must be added there, as `Types` is. Polling refuses `RequestElevation`, because every snapshot would show a prompt. Providers never prompt, and leave values they may not read null instead of looking for them elsewhere.
- **`AkiraJsonContext`** — `System.Text.Json` source-generated context. Every new snapshot type and its `SnapshotResult<T>` wrappers **must** be registered here with `[JsonSerializable]` attributes to maintain AOT compatibility.

All DTOs use `{ get; init; }` properties with full nullable annotations and are intentionally immutable.

### Windows provider pattern (src/Akira.Windows/)

Two abstract base classes handle all boilerplate:

- **`WmiSnapshotProvider<TSnapshot>`** — for WMI classes that return a single object (e.g. `Win32_BIOS`). Override `WmiClassName` and `Map(properties)`.
- **`WmiCollectionSnapshotProvider<TSnapshot>`** — for WMI classes that return multiple objects (e.g. `Win32_Processor`). Same overrides, returns `TSnapshot[]`.

Both accept `IWmiQueryExecutor`, which enables unit testing without touching real WMI. Override `WmiNamespace` (default: `root\CIMV2`) for providers that query other namespaces (e.g. thermal zones use `root\WMI`).

**`WmiValueConverter`** — static helpers (`AsString`, `AsBool`, `AsUInt32`, `AsDateTime`, etc.) for converting raw `object?` WMI property values to typed CLR values. Use these in every `Map()` implementation.

Behavior to know: an empty WMI result is `Fail` for singleton providers but `Ok` with an empty array for collection providers. Only cancellation escapes a provider; other exceptions become `Fail`, and a WMI class missing on the machine becomes `IsSupported = false`. A property that fails conversion is left null and reported in `Warnings` with `IsPartial`; finding it relies on `Map()` converting each property independently. Match each `WmiValueConverter` call to the property's real CIM type (check with `Get-CimClass`); `FakeWmiQueryExecutor` accepts any type, so only the schema test in `ProviderResilienceTests` catches a wrong converter.

Two values do not come from the WMI class of their provider, because WMI reports them wrongly: the CPU load (`ProcessorLoadExecutor`) and video memory of 4 GB or more (`VideoMemory`, from the registry).

### Linux provider pattern (src/Akira.Linux/)

Providers extend **`LinuxSnapshotProvider<TSnapshot>`** and implement `Read(LinuxReader)`. They read `/proc`, `/sys` and `/etc` directly; do not start other programs. All access goes through `ILinuxSystem`, so tests use `FakeLinuxSystem`.

`LinuxReader` returns null for a missing file and turns a denied one into a warning (`IsPartial`). If the main source is denied, let the `UnauthorizedAccessException` escape, and the base class returns `Fail`. Call `RequireDirectory` on the main source so that a machine without it reports `IsSupported = false`. Keep Win32 units and codes, and leave properties with no Linux equivalent null. Use `reader.TimeZone` instead of `TimeZoneInfo.Local`, which does not follow changes; never call `TimeZoneInfo.ClearCachedData()`, because it breaks conversions in the application. Do not query the size of a network mount: it can block forever. Read files that a user can replace, such as those in a home directory, with `ReadUserText`: a pipe or a link to `/dev/zero` never ends.

### macOS provider pattern (src/Akira.MacOS/)

Providers extend **`MacOSSnapshotProvider<TSnapshot>`** and implement `Read(MacOSReader)`, with the same rules for missing and denied sources as on Linux. All access goes through `IMacOSSystem`, so tests use `FakeMacOSSystem`. Do not start other programs.

`ReadPropertyList` skips files that never end or are larger than 1 MB, because users can replace some of them.

`MacOSSystem` is the only class that calls the system: `NativeMethods` holds the P/Invoke declarations, and `Registry`, `Kernel`, `Processes`, `Sensors` and `CoreFoundation` each wrap one source. Structures are read by offset from byte buffers. The two architectures differ: `getfsstat` needs the `$INODE64` entry point on Intel, and Apple silicon has no SMBIOS table, board ID or CPU vendor. Release what functions with `Create` or `Copy` in their name return (`CoreFoundation.Take` does). Unit tests cannot find mistakes in native code, so check changes on a real Mac.

### Testing Windows providers

Use `FakeWmiQueryExecutor` (in `tests/Akira.Tests.Windows/`) to inject pre-configured rows without a real WMI connection:

```csharp
var fake = FakeWmiQueryExecutor.WithSingleRow(new Dictionary<string, object?>
{
    ["Name"] = "Intel(R) Core(TM) i9",
    ["NumberOfCores"] = (uint)8,
});
var provider = new ProcessorSnapshotProvider(fake);
var result = await provider.GetSnapshotAsync();
```

### Adding a new snapshot type

1. Add the DTO to `src/Akira/` — immutable, `{ get; init; }`, fully nullable.
2. Register `[JsonSerializable(typeof(NewSnapshot))]` and `[JsonSerializable(typeof(SnapshotResult<NewSnapshot>))]` in `AkiraJsonContext.cs`.
3. Add the `SnapshotResult<NewSnapshot>?` property to `MachineSnapshot`.
4. Add the type to `SnapshotTypes`, and to one of its categories.
5. Implement a provider in `src/Akira.Windows/` by extending `WmiSnapshotProvider<T>` or `WmiCollectionSnapshotProvider<T>`.
6. Implement the Linux provider in `src/Akira.Linux/` by extending `LinuxSnapshotProvider<T>`, and the macOS provider in `src/Akira.MacOS/` by extending `MacOSSnapshotProvider<T>`.
7. Add the type to `MachineSnapshotProviders` (the property and `Select`) and `MachineSnapshotCollectorBase`, and the providers to the `MachineSnapshotCollector` of their package.
8. Add provider tests using `FakeWmiQueryExecutor`, `FakeLinuxSystem` and `FakeMacOSSystem`. `SnapshotTypesTests` and `SnapshotSelectionTests` fail if step 4 or 7 is incomplete.

## Deployment

NuGet packages are published automatically when a GitHub Release is created. The CI workflow builds, tests, packs, and pushes to both NuGet.org and GitHub Packages. Do not manually push packages.

All packages share `<Version>` in `src/Directory.Build.props`. CI refuses to publish if the release tag is not `v<Version>`. Record user-visible changes in `CHANGELOG.md`.

`README.md` is also the package page on NuGet.org, which does not render HTML or relative paths. Use only Markdown, with full URLs for images and links.
