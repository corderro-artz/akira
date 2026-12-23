# ServiceSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ServiceSnapshotProvider.cs)

The internal and private members of [`ServiceSnapshotProvider`](../../reference/linux/ServiceSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `UnitDirectories` | `string[]` | Where units are, highest priority first: a unit in /etc replaces one of the same name in /usr/lib. |

## Methods

### IsAlias(LinuxReader, string, string) { #isalias-linuxreader-string-string }

```csharp
private static bool IsAlias(LinuxReader reader, string name, string path)
```

Returns whether a unit is a second name of another one. It then links to a unit with another name. A disabled ("masked") unit links to /dev/null instead.

**Parameters**

- `reader` - Reads the link.
- `name` - The file name of the unit.
- `path` - Full path of the unit.

**Returns**

Whether it is an alias.

### IsService(string) { #isservice-string }

```csharp
private static bool IsService(string name)
```

Returns whether a unit of systemd is a service.

**Parameters**

- `name` - The file name of the unit.

**Returns**

Whether it is a service.

### Map(LinuxReader, string, string, HashSet&lt;string&gt;, Dictionary&lt;string, uint?&gt;, string?) { #map-linuxreader-string-string-hashset-string-dictionary-string-uint-string }

```csharp
private static ServiceSnapshot Map(LinuxReader reader, string name, string path, HashSet<string> started, Dictionary<string, uint?> running, string? host)
```

Reads one service.

**Parameters**

- `reader` - Reads the files.
- `name` - The file name of the unit.
- `path` - Full path of the unit.
- `started` - The units that start with the system.
- `running` - The services that [`Running`](#running-linuxreader) returned.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override ServiceSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

### Running(LinuxReader) { #running-linuxreader }

```csharp
private static Dictionary<string, uint?> Running(LinuxReader reader)
```

Returns the services that have a control group, with their lowest process ID.

**Parameters**

- `reader` - Reads the control groups.

**Returns**

The process IDs, by service.
