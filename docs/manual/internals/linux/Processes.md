# Processes

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Processes.cs)

```csharp
internal static class Processes
```

The processes and the start time of the system, from /proc.

## Methods

### BootTime(LinuxReader) { #boottime-linuxreader }

```csharp
public static DateTimeOffset? BootTime(LinuxReader reader)
```

Reads when the system started.

**Parameters**

- `reader` - Reads the file.

**Returns**

The time, or `null` if it is not known.

### Ids(LinuxReader) { #ids-linuxreader }

```csharp
public static IEnumerable<string> Ids(LinuxReader reader)
```

Lists the running processes.

**Parameters**

- `reader` - Reads the directory.

**Returns**

The process IDs, as text.
