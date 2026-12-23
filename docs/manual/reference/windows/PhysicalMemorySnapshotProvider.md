# PhysicalMemorySnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/PhysicalMemorySnapshotProvider.cs)

```csharp
public sealed class PhysicalMemorySnapshotProvider : WmiCollectionSnapshotProvider<PhysicalMemorySnapshot>, ISnapshotProvider<PhysicalMemorySnapshot[]>
```

WMI provider for [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md). Queries Win32_PhysicalMemory.

## Constructors

### PhysicalMemorySnapshotProvider(IWmiQueryExecutor?) { #physicalmemorysnapshotprovider-iwmiqueryexecutor }

```csharp
public PhysicalMemorySnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override PhysicalMemorySnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
