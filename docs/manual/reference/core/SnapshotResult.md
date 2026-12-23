# SnapshotResult&lt;T&gt;

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/SnapshotResult.cs)

```csharp
public sealed class SnapshotResult<T>
```

Wraps the result of a snapshot collection attempt with metadata, timing, and error information.

**Type parameters**

- `T` - The snapshot data type.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollectedAtUtc` | `DateTimeOffset` | UTC timestamp when the snapshot was collected. |
| `Data` | `T?` | The collected snapshot data, or `null` if collection failed. |
| `DurationMs` | `double` | Time taken to collect the snapshot, in milliseconds. |
| `Error` | `string?` | Error message if collection failed. |
| `IsPartial` | `bool` | Whether some values could not be read. `Warnings` says which. |
| `IsSupported` | `bool` | Whether the platform and machine support the snapshot type. |
| `Source` | `string?` | Name identifying the provider, such as `WMI:Win32_BIOS` or `/proc/cpuinfo`. |
| `Success` | `bool` | Whether the collection completed successfully. If so, `Data` is set, and otherwise `Error`. |
| `Warnings` | `string[]?` | Non-fatal warnings encountered during collection. |

## Methods

### Fail(string, string, double) { #fail-string-string-double }

```csharp
public static SnapshotResult<T> Fail(string source, string error, double durationMs)
```

Creates a failed result.

**Parameters**

- `source` - Name identifying the provider.
- `error` - Why the collection failed.
- `durationMs` - Time taken, in milliseconds.

**Returns**

The result.

### Ok(T, string, double, IReadOnlyCollection&lt;string&gt;?) { #ok-t-string-double-ireadonlycollection-string }

```csharp
public static SnapshotResult<T> Ok(T data, string source, double durationMs, IReadOnlyCollection<string>? warnings = null)
```

Creates a successful result, which is partial if there are warnings.

**Parameters**

- `data` - The collected data.
- `source` - Name identifying the provider.
- `durationMs` - Time taken, in milliseconds.
- `warnings` - Why some values could not be read, if any.

**Returns**

The result.

### Unsupported(string, string, double) { #unsupported-string-string-double }

```csharp
public static SnapshotResult<T> Unsupported(string source, string error = "Not supported on the current platform.", double durationMs = 0)
```

Creates a result for a snapshot type that the platform or machine does not support.

**Parameters**

- `source` - Name identifying the provider.
- `error` - What is missing.
- `durationMs` - Time taken, in milliseconds.

**Returns**

The result.
