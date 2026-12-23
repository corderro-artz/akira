# StartupCommandSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/StartupCommandSnapshotProvider.cs)

The internal and private members of [`StartupCommandSnapshotProvider`](../../reference/linux/StartupCommandSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllUsers = "/etc/xdg/autostart"` | `string` | The directory with the programs that start for every user. |

## Methods

### Entries(LinuxReader, string, string) { #entries-linuxreader-string-string }

```csharp
private static IEnumerable<StartupCommandSnapshot> Entries(LinuxReader reader, string directory, string user)
```

Reads the entries in one directory.

**Parameters**

- `reader` - Reads the files.
- `directory` - Full path of the directory.
- `user` - Who the entries are for.

**Returns**

One snapshot for each program that starts.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override StartupCommandSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.
