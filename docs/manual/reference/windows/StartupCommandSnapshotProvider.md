# StartupCommandSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/StartupCommandSnapshotProvider.cs)

```csharp
public sealed class StartupCommandSnapshotProvider : WmiCollectionSnapshotProvider<StartupCommandSnapshot>, ISnapshotProvider<StartupCommandSnapshot[]>
```

WMI provider for [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md). Queries Win32_StartupCommand.

## Constructors

### StartupCommandSnapshotProvider(IWmiQueryExecutor?) { #startupcommandsnapshotprovider-iwmiqueryexecutor }

```csharp
public StartupCommandSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override StartupCommandSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
