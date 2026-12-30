# DesktopMonitorSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Providers/DesktopMonitorSnapshotProvider.cs)

```csharp
public sealed class DesktopMonitorSnapshotProvider : WmiCollectionSnapshotProvider<DesktopMonitorSnapshot>, ISnapshotProvider<DesktopMonitorSnapshot[]>
```

Display provider for [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md). Queries native CCD and retains WMI as a legacy fallback.

## Constructors

### DesktopMonitorSnapshotProvider(IWmiQueryExecutor?) { #desktopmonitorsnapshotprovider-iwmiqueryexecutor }

```csharp
public DesktopMonitorSnapshotProvider(IWmiQueryExecutor? executor = null)
```

Creates the monitor provider.

**Parameters**

- `executor` - An explicit WMI executor for legacy queries, or null to read the native desktop.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### GetSnapshotAsync(CancellationToken) { #getsnapshotasync-cancellationtoken }

```csharp
public override Task<SnapshotResult<DesktopMonitorSnapshot[]>> GetSnapshotAsync(CancellationToken cancellationToken = default)
```

Uses native CCD for the running desktop and preserves WMI as a partial fallback.

**Parameters**

- `cancellationToken` - Cancels the collection.

**Returns**

The display inventory or a partial legacy fallback.

### Map(WmiRow) { #map-wmirow }

```csharp
protected override DesktopMonitorSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
