# MacOSSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/MacOSSnapshotProvider.cs)

The internal and private members of [`MacOSSnapshotProvider<TSnapshot>`](../../reference/macos/MacOSSnapshotProvider.md).

## Constructors

### MacOSSnapshotProvider(IMacOSSystem?) { #macossnapshotprovider-imacossystem }

```csharp
private protected MacOSSnapshotProvider(IMacOSSystem? system)
```

Initializes the provider.

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_system` | [`IMacOSSystem`](../../reference/macos/IMacOSSystem.md) | The system to read. |

## Methods

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected abstract TSnapshot Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.
