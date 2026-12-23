# DesktopMonitorSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/DesktopMonitorSnapshotProvider.cs)

```csharp
public sealed class DesktopMonitorSnapshotProvider : WmiCollectionSnapshotProvider<DesktopMonitorSnapshot>, ISnapshotProvider<DesktopMonitorSnapshot[]>
```

WMI provider for [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md). Queries Win32_DesktopMonitor.

## Constructors

### DesktopMonitorSnapshotProvider(IWmiQueryExecutor?) { #desktopmonitorsnapshotprovider-iwmiqueryexecutor }

```csharp
public DesktopMonitorSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override DesktopMonitorSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
