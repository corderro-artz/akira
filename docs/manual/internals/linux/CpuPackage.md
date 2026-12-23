# CpuPackage

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/CpuPackage.cs)

```csharp
internal sealed record CpuPackage
```

One physical processor.

## Constructors

### CpuPackage(string, IReadOnlyList&lt;Dictionary&lt;string, string&gt;&gt;) { #cpupackage-string-ireadonlylist-dictionary-string-string }

```csharp
public CpuPackage(string Id, IReadOnlyList<Dictionary<string, string>> Processors)
```

**Parameters**

- `Id` - The number of the processor.
- `Processors` - The /proc/cpuinfo entry of each logical processor in it.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_flags` | `HashSet<string>` | The features, which x86 calls flags. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Id` | `string` | The number of the processor. |
| `Processors` | `IReadOnlyList<Dictionary<string, string>>` | The /proc/cpuinfo entry of each logical processor in it. |

### this[string] { #this-string }

```csharp
public string? this[string key] { get; }
```

Returns a value of the first logical processor, because they all have the same.

**Parameters**

- `key` - The name of the value, such as `model name`.

## Methods

### HasFlag(string) { #hasflag-string }

```csharp
public bool HasFlag(string flag)
```

Returns whether the processor has a feature.

**Parameters**

- `flag` - The name that the kernel uses.

**Returns**

Whether it has the feature.
