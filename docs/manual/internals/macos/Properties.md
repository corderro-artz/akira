# Properties

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Properties.cs)

```csharp
internal static class Properties
```

Reads values from property lists and the registry. A missing value is `null`.

## Methods

### Flag(IReadOnlyDictionary&lt;string, object?&gt;, string) { #flag-ireadonlydictionary-string-object-string }

```csharp
public static bool? Flag(this IReadOnlyDictionary<string, object?> properties, string key)
```

Returns a value that is true or false.

**Parameters**

- `properties` - The values.
- `key` - The name of the value.

**Returns**

The value, or `null` if there is none.

### Group(IReadOnlyDictionary&lt;string, object?&gt;, string) { #group-ireadonlydictionary-string-object-string }

```csharp
public static IReadOnlyDictionary<string, object?> Group(this IReadOnlyDictionary<string, object?> properties, string key)
```

Returns values that are grouped under one name.

**Parameters**

- `properties` - The values.
- `key` - The name of the group.

**Returns**

The values in the group, or none if there is no such group.

### Number(IReadOnlyDictionary&lt;string, object?&gt;, string) { #number-ireadonlydictionary-string-object-string }

```csharp
public static ulong? Number(this IReadOnlyDictionary<string, object?> properties, string key)
```

Returns a number.

**Parameters**

- `properties` - The values.
- `key` - The name of the value.

**Returns**

The number, or `null` if there is none or it is negative.

### Text(byte[]) { #text-byte }

```csharp
public static string? Text(byte[] bytes)
```

Converts bytes that end with zero, or with the end of the array.

**Parameters**

- `bytes` - The bytes.

**Returns**

The text, or `null` if it is empty.

### Text(IReadOnlyDictionary&lt;string, object?&gt;, string) { #text-ireadonlydictionary-string-object-string }

```csharp
public static string? Text(this IReadOnlyDictionary<string, object?> properties, string key)
```

Returns text, which the registry stores as a string or as bytes that end with zero.

**Parameters**

- `properties` - The values.
- `key` - The name of the value.

**Returns**

The text, or `null` if there is none.

### WithParents(RegistryEntry) { #withparents-registryentry }

```csharp
public static IEnumerable<RegistryEntry> WithParents(this RegistryEntry entry)
```

Returns the entry and the devices and drivers above it, nearest first.

**Parameters**

- `entry` - The entry.

**Returns**

The entry and its parents.
