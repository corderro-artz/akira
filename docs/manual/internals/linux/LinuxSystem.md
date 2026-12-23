# LinuxSystem

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/LinuxSystem.cs)

The internal and private members of [`LinuxSystem`](../../reference/linux/LinuxSystem.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BufferSize = 65536` | `int` | The first size of the read buffer. Almost every file in /proc and /sys is smaller. |

## Methods

### Grow(ref byte[]) { #grow-ref-byte }

```csharp
private static void Grow(ref byte[] buffer)
```

Replaces a full buffer with one of twice the size and the same content.

**Parameters**

- `buffer` - The buffer to replace.

### Read&lt;T&gt;(string, Func&lt;ReadOnlySpan&lt;byte&gt;, T&gt;) { #read-t-string-func-readonlyspan-byte-t }

```csharp
private static T? Read<T>(string path, Func<ReadOnlySpan<byte>, T> convert) where T : class
```

Reads a file to its end, because those in /proc and /sys report a size that differs from their content. The buffer is shared, because a snapshot reads hundreds of small files.

**Type parameters**

- `T` - The type of the result.

**Parameters**

- `path` - Full path of the file.
- `convert` - Converts the content, which is only valid during the call.

**Returns**

The result, or `null` if the file does not exist or has no value.
