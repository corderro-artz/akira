# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ProcessorSnapshotProvider.cs)

```csharp
public sealed class ProcessorSnapshotProvider : WmiCollectionSnapshotProvider<ProcessorSnapshot>, ISnapshotProvider<ProcessorSnapshot[]>
```

WMI provider for [`ProcessorSnapshot`](../core/ProcessorSnapshot.md). Queries Win32_Processor, and measures the load itself, because WMI takes a second for it.

## Constructors

### ProcessorSnapshotProvider(IWmiQueryExecutor?) { #processorsnapshotprovider-iwmiqueryexecutor }

```csharp
public ProcessorSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override ProcessorSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
