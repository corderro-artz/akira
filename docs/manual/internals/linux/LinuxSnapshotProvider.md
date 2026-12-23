# LinuxSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/LinuxSnapshotProvider.cs)

The internal and private members of [`LinuxSnapshotProvider<TSnapshot>`](../../reference/linux/LinuxSnapshotProvider.md).

## Constructors

### LinuxSnapshotProvider(ILinuxSystem?) { #linuxsnapshotprovider-ilinuxsystem }

```csharp
private protected LinuxSnapshotProvider(ILinuxSystem? system)
```

Initializes the provider.

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_system` | [`ILinuxSystem`](../../reference/linux/ILinuxSystem.md) | The system to read. |

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected abstract TSnapshot Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.
