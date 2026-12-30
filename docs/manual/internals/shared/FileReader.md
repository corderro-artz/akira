# FileReader

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Shared/FileReader.cs)

```csharp
internal abstract class FileReader
```

Reads values for one snapshot from files. A missing value is `null`. A value the current user may not read is also `null`, and adds a warning that marks the result as partial.

## Constructors

### FileReader(CancellationToken) { #filereader-cancellationtoken }

```csharp
protected FileReader(CancellationToken cancellationToken)
```

**Parameters**

- `cancellationToken` - Stops the snapshot before the next value is read.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_denied` | `SortedSet<string>` | The paths that the current user may not read. |
| `_warnings` | `List<string>` | The other warnings. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Warnings` | `IReadOnlyList<string>` | What could not be read, for [`SnapshotResult<T>.Warnings`](../../reference/core/SnapshotResult.md#properties). |

## Methods

### Allowed&lt;T&gt;(string, Func&lt;T?&gt;) { #allowed-t-string-func-t }

```csharp
protected T? Allowed<T>(string path, Func<T?> read) where T : class
```

Reads a path, or adds a warning and returns `null` if that is denied.

**Type parameters**

- `T` - The type of the content.

**Parameters**

- `path` - The path to name in the warning.
- `read` - Reads the path.

**Returns**

What `read` returned, or `null`.

### KeyValues(string, char) { #keyvalues-string-char }

```csharp
public Dictionary<string, string> KeyValues(string path, char separator)
```

Reads `key=value` or `key: value` lines. The first of a repeated key wins.

**Parameters**

- `path` - Full path of the file.
- `separator` - The character between key and value.

**Returns**

The values, by key.

### Lines(string) { #lines-string }

```csharp
public string[] Lines(string path)
```

Reads the lines of a file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The lines, or none if the file is missing.

### List(string) { #list-string }

```csharp
public IReadOnlyList<string> List(string directory)
```

Lists a directory.

**Parameters**

- `directory` - Full path of the directory.

**Returns**

The names in it, or none if it is missing.

### ListDirectory(string) { #listdirectory-string }

```csharp
protected abstract IReadOnlyList<string>? ListDirectory(string path)
```

Lists a directory.

**Parameters**

- `path` - Full path of the directory.

**Returns**

The names in it, or `null` if it is missing.

### MeasureLoad&lt;T&gt;(string, Func&lt;T?&gt;, Func&lt;T, T, ushort?&gt;) { #measureload-t-string-func-t-func-t-t-ushort }

```csharp
public ushort? MeasureLoad<T>(string source, Func<T?> read, Func<T, T, ushort?> between) where T : struct
```

Samples system-wide processor time once for all physical processors.

**Type parameters**

- `T` - The native counters.

**Parameters**

- `source` - The source to name in warnings.
- `read` - Reads cumulative counters.
- `between` - Converts two samples into a percentage.

**Returns**

The percentage, or `null` when the counters are unavailable.

### ReadFile(string) { #readfile-string }

```csharp
protected abstract string? ReadFile(string path)
```

Reads the text of a file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text, or `null` if the file is missing.

### RequireDirectory(string) { #requiredirectory-string }

```csharp
public void RequireDirectory(string path)
```

Stops with an unsupported result if the system does not have a directory.

**Parameters**

- `path` - Full path of the directory.

### Text(string) { #text-string }

```csharp
public string? Text(string path)
```

Reads the text of a file, without spaces and line breaks around it.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text, or `null` if there is none.

### Warn(string) { #warn-string }

```csharp
public void Warn(string warning)
```

Adds a warning.

**Parameters**

- `warning` - The text.
