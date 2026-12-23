# TimeZoneSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/TimeZoneSnapshotProvider.cs)

```csharp
public sealed class TimeZoneSnapshotProvider : WmiSnapshotProvider<TimeZoneSnapshot>, ISnapshotProvider<TimeZoneSnapshot>
```

WMI provider for [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md). Queries Win32_TimeZone.

## Constructors

### TimeZoneSnapshotProvider(IWmiQueryExecutor?) { #timezonesnapshotprovider-iwmiqueryexecutor }

```csharp
public TimeZoneSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override TimeZoneSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
