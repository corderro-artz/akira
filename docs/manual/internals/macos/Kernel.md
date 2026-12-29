# Kernel

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Kernel.cs)

```csharp
internal static class Kernel
```

Reads values of the kernel, as the `sysctl` command does.

## Methods

### Read(string) { #read-string }

```csharp
public static byte[]? Read(string name)
```

Reads a value.

**Parameters**

- `name` - The name of the value, such as `kern.hostname`.

**Returns**

The bytes, or `null` if the kernel does not have the value.

### Read(string, int) { #read-string-int }

```csharp
public static byte[]? Read(string name, int processId)
```

Reads a value that takes a process ID after its name.

**Parameters**

- `name` - The name of the value.
- `processId` - The process ID.

**Returns**

The bytes, or `null` if the kernel does not have the value.

### Read(Query) { #read-query }

```csharp
private static byte[]? Read(Kernel.Query query)
```

Reads a value. It can grow between asking for its size and reading it, such as the list of processes, so a value that does not fit is read again.

**Parameters**

- `query` - Asks the kernel.

**Returns**

The bytes, or `null` if the kernel does not have the value.

### ReadProcessorTicks() { #readprocessorticks }

```csharp
public static (uint User, uint System, uint Idle, uint Nice)? ReadProcessorTicks()
```

Reads the four counters in Mach's host_cpu_load_info structure.

**Returns**

Ticks by state, or `null` when the host port is unavailable.
