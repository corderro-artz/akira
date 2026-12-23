# StartupCommandSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/StartupCommandSnapshotProvider.cs)

The internal and private members of [`StartupCommandSnapshotProvider`](../../reference/macos/StartupCommandSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllUsers = "/Library/LaunchAgents"` | `string` | The directory with the programs that start for every user. |

## Methods

### Entries(MacOSReader, string, string) { #entries-macosreader-string-string }

```csharp
private static IEnumerable<StartupCommandSnapshot> Entries(MacOSReader reader, string directory, string user)
```

Reads the jobs in one directory.

**Parameters**

- `reader` - Reads the files.
- `directory` - Full path of the directory.
- `user` - Who the jobs are for.

**Returns**

One snapshot for each program that starts.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override StartupCommandSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.
