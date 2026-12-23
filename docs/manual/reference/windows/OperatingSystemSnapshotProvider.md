# OperatingSystemSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/OperatingSystemSnapshotProvider.cs)

```csharp
public sealed class OperatingSystemSnapshotProvider : WmiSnapshotProvider<OperatingSystemSnapshot>, ISnapshotProvider<OperatingSystemSnapshot>
```

WMI provider for [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md). Queries Win32_OperatingSystem, and counts the processes itself, because WMI takes a quarter of a second for it.

## Constructors

### OperatingSystemSnapshotProvider(IWmiQueryExecutor?) { #operatingsystemsnapshotprovider-iwmiqueryexecutor }

```csharp
public OperatingSystemSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override OperatingSystemSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
