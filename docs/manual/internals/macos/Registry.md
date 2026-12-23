# Registry

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Registry.cs)

```csharp
internal static class Registry
```

Reads the IOKit registry, which holds the devices and their drivers.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `NameSize = 128` | `int` | The longest name of an entry or class (io_name_t). |

## Methods

### Find(string) { #find-string }

```csharp
public static IReadOnlyList<RegistryEntry> Find(string className)
```

Lists the entries of a class, with the entries above them.

**Parameters**

- `className` - The name of the class, such as `IOMedia`.

**Returns**

The entries.

### Get(string) { #get-string }

```csharp
public static RegistryEntry? Get(string path)
```

Returns one entry.

**Parameters**

- `path` - The path in the registry, starting with the name of the plane.

**Returns**

The entry, or `null` if there is none.

### Read(uint) { #read-uint }

```csharp
private static RegistryEntry Read(uint handle)
```

Reads an entry without those above it.

**Parameters**

- `handle` - The handle of the entry.

**Returns**

The entry.

### TakeWithParents(uint, Dictionary&lt;ulong, RegistryEntry&gt;) { #takewithparents-uint-dictionary-ulong-registryentry }

```csharp
private static RegistryEntry TakeWithParents(uint handle, Dictionary<ulong, RegistryEntry> known)
```

Reads an entry and those above it, and releases the handle.

**Parameters**

- `handle` - The handle of the entry.
- `known` - The entries that were read before, by ID.

**Returns**

The entry.
