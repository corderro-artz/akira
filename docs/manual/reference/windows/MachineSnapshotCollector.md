# MachineSnapshotCollector

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/MachineSnapshotCollector.cs)

```csharp
public sealed class MachineSnapshotCollector : MachineSnapshotCollectorBase, IMachineSnapshotCollector
```

Collects a [`MachineSnapshot`](../core/MachineSnapshot.md) from WMI. The path and command line of other users' processes, and temperatures on some machines, need administrator rights.

## Constructors

### MachineSnapshotCollector(MachineSnapshotOptions?, IWmiQueryExecutor?) { #machinesnapshotcollector-machinesnapshotoptions-iwmiqueryexecutor }

```csharp
public MachineSnapshotCollector(MachineSnapshotOptions? options = null, IWmiQueryExecutor? executor = null)
```

**Parameters**

- `options` - What to include, or `null` for the defaults.
- `executor` - Runs the WMI queries, or `null` for WMI itself.

## Properties

### ProtectedTypes { #protectedtypes }

```csharp
protected override SnapshotTypes ProtectedTypes { get; }
```

The types that contain more when they are read as administrator or root. The elevated helper reads only these.

## Methods

### CreateProviders(MachineSnapshotOptions) { #createproviders-machinesnapshotoptions }

```csharp
protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options)
```

Creates the providers for a complete snapshot.

**Parameters**

- `options` - What to include.

**Returns**

The providers. A type the platform does not have is `null`.
