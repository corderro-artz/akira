# Files

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/Files.cs)

```csharp
internal static class Files
```

Reads files and directories, where a missing one is a normal case.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LargestUserFile = 1048576` | `int` | Largest file read by [`ReadUserFile`](#readuserfile-string), in bytes. |

## Methods

### IgnoreMissing&lt;T&gt;(Func&lt;T?&gt;) { #ignoremissing-t-func-t }

```csharp
public static T? IgnoreMissing<T>(Func<T?> read) where T : class
```

Returns `null` for files that are missing or cannot be read for another reason than permissions, such as a process in /proc that ended, or hardware without a value in /sys.

**Type parameters**

- `T` - The type of the content.

**Parameters**

- `read` - Reads the file.

**Returns**

What `read` returned, or `null`.

### List(string) { #list-string }

```csharp
public static IReadOnlyList<string>? List(string directory)
```

Returns the names in a directory, sorted, or `null` if it does not exist.

**Parameters**

- `directory` - Full path of the directory.

**Returns**

The names, without their path.

### ReadUserFile(string) { #readuserfile-string }

```csharp
public static byte[]? ReadUserFile(string path)
```

Reads a file that any user can replace, for example with a pipe or a link to a device that never ends. Returns `null` if it is missing, empty or too large. Pipes and devices have no length, and neither do files in /proc.

**Parameters**

- `path` - Full path of the file.

**Returns**

The content.
