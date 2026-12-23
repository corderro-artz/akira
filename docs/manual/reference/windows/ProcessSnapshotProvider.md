# ProcessSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ProcessSnapshotProvider.cs)

```csharp
public sealed class ProcessSnapshotProvider : WmiCollectionSnapshotProvider<ProcessSnapshot>, ISnapshotProvider<ProcessSnapshot[]>
```

WMI provider for [`ProcessSnapshot`](../core/ProcessSnapshot.md). Queries Win32_Process.

## Constructors

### ProcessSnapshotProvider(IWmiQueryExecutor?, bool) { #processsnapshotprovider-iwmiqueryexecutor-bool }

```csharp
public ProcessSnapshotProvider(IWmiQueryExecutor? executor = null, bool includeCommandLine = false)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.
- `includeCommandLine` - Whether to include command lines, which can contain secrets.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override ProcessSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
