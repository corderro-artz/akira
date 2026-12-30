# RegistryEntry

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.MacOS/RegistryEntry.cs)

```csharp
public sealed record RegistryEntry
```

A device or driver in the IOKit registry.

## Constructors

### RegistryEntry(string, string, IReadOnlyDictionary&lt;string, object?&gt;, RegistryEntry?) { #registryentry-string-string-ireadonlydictionary-string-object-registryentry }

```csharp
public RegistryEntry(string Name, string ClassName, IReadOnlyDictionary<string, object?> Properties, RegistryEntry? Parent = null)
```

**Parameters**

- `Name` - Name of the entry.
- `ClassName` - Class of the driver object.
- `Properties` - Values by key. Each is a `string`, `bool`, `long`, `double`, `DateTime`, byte array, object array, or a dictionary like this one.
- `Parent` - The device or driver that provides this one, or `null` at the top.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ClassName` | `string` | Class of the driver object. |
| `Name` | `string` | Name of the entry. |
| `Parent` | `RegistryEntry?` | The device or driver that provides this one, or `null` at the top. |
| `Properties` | `IReadOnlyDictionary<string, object?>` | Values by key. Each is a `string`, `bool`, `long`, `double`, `DateTime`, byte array, object array, or a dictionary like this one. |
