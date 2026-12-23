# ComputerSystemSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ComputerSystemSnapshotProvider.cs)

The internal and private members of [`ComputerSystemSnapshotProvider`](../../reference/linux/ComputerSystemSnapshotProvider.md).

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override ComputerSystemSnapshot Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

### SystemType(ulong?) { #systemtype-ulong }

```csharp
private static PCSystemType? SystemType(ulong? chassis)
```

Finds the kind of computer from the type of its case in the SMBIOS table.

**Parameters**

- `chassis` - The chassis type.

**Returns**

The kind of computer, or `null` if the case does not show it.
