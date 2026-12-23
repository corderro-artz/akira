# TimeZoneSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/TimeZoneSnapshotProvider.cs)

```csharp
public sealed class TimeZoneSnapshotProvider : MacOSSnapshotProvider<TimeZoneSnapshot>, ISnapshotProvider<TimeZoneSnapshot>
```

Reads [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime.

## Constructors

### TimeZoneSnapshotProvider(IMacOSSystem?) { #timezonesnapshotprovider-imacossystem }

```csharp
public TimeZoneSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
