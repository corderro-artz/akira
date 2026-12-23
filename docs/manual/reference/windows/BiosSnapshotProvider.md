# BiosSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/BiosSnapshotProvider.cs)

```csharp
public sealed class BiosSnapshotProvider : WmiSnapshotProvider<BiosSnapshot>, ISnapshotProvider<BiosSnapshot>
```

WMI provider for [`BiosSnapshot`](../core/BiosSnapshot.md). Queries Win32_BIOS.

## Constructors

### BiosSnapshotProvider(IWmiQueryExecutor?) { #biossnapshotprovider-iwmiqueryexecutor }

```csharp
public BiosSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override BiosSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
