# MachineSnapshotCollector

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/MachineSnapshotCollector.cs)

```csharp
public sealed class MachineSnapshotCollector : MachineSnapshotCollectorBase, IMachineSnapshotCollector
```

Collects a [`MachineSnapshot`](../core/MachineSnapshot.md) from /proc, /sys and /etc. Serial numbers, memory modules, printers, and details of other users need root.

## Constructors

### MachineSnapshotCollector(MachineSnapshotOptions?, ILinuxSystem?) { #machinesnapshotcollector-machinesnapshotoptions-ilinuxsystem }

```csharp
public MachineSnapshotCollector(MachineSnapshotOptions? options = null, ILinuxSystem? system = null)
```

**Parameters**

- `options` - What to include, or `null` for the defaults.
- `system` - The system to read, or `null` for the running one.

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
