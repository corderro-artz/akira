# Processes

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Processes.cs)

```csharp
internal static class Processes
```

Lists processes. The structures are in the headers sys/sysctl.h and sys/proc_info.h.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EntrySize = 648` | `int` | Size of an entry in the table, a kinfo_proc. |
| `OpenFiles = 1` | `int` | Asks for the list of open files (PROC_PIDLISTFDS). |
| `OpenFileSize = 8` | `int` | Size of an item in the answer to `OpenFiles`, a proc_fdinfo. |
| `PathSize = 4096` | `int` | The longest path that macOS returns (PROC_PIDPATHINFO_MAXSIZE). |
| `Table = "kern.proc.all"` | `string` | Name of the kernel value that holds one entry for each process. |
| `TaskInfo = 4` | `int` | Asks for the use of memory and time (PROC_PIDTASKINFO). |
| `TaskInfoSize = 96` | `int` | Size of the answer to `TaskInfo`, a proc_taskinfo. |
| `Zombie = 5` | `byte` | The state of a process that has ended (SZOMB). |

## Methods

### CountOpenFiles(int) { #countopenfiles-int }

```csharp
private static uint? CountOpenFiles(int id)
```

Counts the open files, sockets and pipes.

**Parameters**

- `id` - The process ID.

**Returns**

The number, or `null` if the current user may not read it.

### ParseArguments(ReadOnlySpan&lt;byte&gt;) { #parsearguments-readonlyspan-byte }

```csharp
public static string[]? ParseArguments(ReadOnlySpan<byte> data)
```

Reads the number of arguments, the path of the program, zeros for alignment, and then the arguments. The environment follows, which can contain secrets and is left out.

**Parameters**

- `data` - The value that the kernel returned.

**Returns**

The arguments, or `null` if there are none.

### ParseTable(ReadOnlySpan&lt;byte&gt;) { #parsetable-readonlyspan-byte }

```csharp
public static List<ProcessInfo> ParseTable(ReadOnlySpan<byte> table)
```

Reads the kernel table, without processes that have ended.

**Parameters**

- `table` - The value of `Table`.

**Returns**

The processes, without the details that need another call.

### Read(bool) { #read-bool }

```csharp
public static IReadOnlyList<ProcessInfo> Read(bool includeArguments)
```

Lists the running processes with their details.

**Parameters**

- `includeArguments` - Whether to read the arguments, which can contain secrets.

**Returns**

The processes.

### ReadPath(int) { #readpath-int }

```csharp
private static string? ReadPath(int id)
```

Reads the path of the program.

**Parameters**

- `id` - The process ID.

**Returns**

The path, or `null` for a process of the kernel.

### ReadUsage(int, double) { #readusage-int-double }

```csharp
private static ProcessUsage? ReadUsage(int id, double nanosecondsPerTick)
```

Reads how much memory and time a process uses.

**Parameters**

- `id` - The process ID.
- `nanosecondsPerTick` - The unit in which the kernel measures time.

**Returns**

The values, or `null` if the current user may not read them.

### Text(ReadOnlySpan&lt;byte&gt;) { #text-readonlyspan-byte }

```csharp
private static string Text(ReadOnlySpan<byte> bytes)
```

Converts bytes that end with zero, or with the end of the span.

**Parameters**

- `bytes` - The bytes.

**Returns**

The text.
