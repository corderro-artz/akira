# TimeZoneSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/TimeZoneSnapshotProvider.cs)

```csharp
public sealed class TimeZoneSnapshotProvider : LinuxSnapshotProvider<TimeZoneSnapshot>, ISnapshotProvider<TimeZoneSnapshot>
```

Reads [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime.

## Constructors

### TimeZoneSnapshotProvider(ILinuxSystem?, TimeZoneInfo?) { #timezonesnapshotprovider-ilinuxsystem-timezoneinfo }

```csharp
public TimeZoneSnapshotProvider(ILinuxSystem? system = null, TimeZoneInfo? timeZone = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.
- `timeZone` - The time zone to describe, or `null` for the local one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
