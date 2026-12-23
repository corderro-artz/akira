# EnvironmentVariableSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/EnvironmentVariableSnapshotProvider.cs)

```csharp
public sealed class EnvironmentVariableSnapshotProvider : WmiCollectionSnapshotProvider<EnvironmentVariableSnapshot>, ISnapshotProvider<EnvironmentVariableSnapshot[]>
```

WMI provider for [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md). Queries Win32_Environment.

## Constructors

### EnvironmentVariableSnapshotProvider(IWmiQueryExecutor?, bool) { #environmentvariablesnapshotprovider-iwmiqueryexecutor-bool }

```csharp
public EnvironmentVariableSnapshotProvider(IWmiQueryExecutor? executor = null, bool includeValues = false)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.
- `includeValues` - Whether to include variable values, which can contain secrets.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override EnvironmentVariableSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
