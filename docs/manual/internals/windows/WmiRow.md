# WmiRow

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiRow.cs)

The internal and private members of [`WmiRow`](../../reference/windows/WmiRow.md).

## Constructors

### WmiRow(IReadOnlyDictionary&lt;string, object?&gt;, int, List&lt;string&gt;) { #wmirow-ireadonlydictionary-string-object-int-list-string }

```csharp
internal WmiRow(IReadOnlyDictionary<string, object?> properties, int index, List<string> warnings)
```

Initializes a row.

**Parameters**

- `properties` - The values, by property name.
- `index` - The position of the object in the result of the query, for warnings.
- `warnings` - Receives the warnings.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_index` | `int` | The number of the row, for the warnings. |
| `_properties` | `IReadOnlyDictionary<string, object?>` | The values, by property. |
| `_warnings` | `List<string>` | Receives the values that could not be converted. |

## Methods

### GetObject&lt;T&gt;(string, Func&lt;object, T?&gt;) { #getobject-t-string-func-object-t }

```csharp
private T? GetObject<T>(string name, Func<object, T?> convert) where T : class
```

Reads a text or a list.

**Type parameters**

- `T` - The type of the value.

**Parameters**

- `name` - The name of the property.
- `convert` - Converts the value.

**Returns**

The value, or `null` if there is none.

### GetValue&lt;T&gt;(string, Func&lt;object, T&gt;) { #getvalue-t-string-func-object-t }

```csharp
private T? GetValue<T>(string name, Func<object, T> convert) where T : struct
```

Reads a number or another structure.

**Type parameters**

- `T` - The type of the value.

**Parameters**

- `name` - The name of the property.
- `convert` - Converts the value.

**Returns**

The value, or `null` if there is none.

### ToEnum&lt;T&gt;(object) { #toenum-t-object }

```csharp
private static T ToEnum<T>(object value) where T : struct, Enum
```

Converts a code.

**Type parameters**

- `T` - The enum with the meaning of each code.

**Parameters**

- `value` - The code.

**Returns**

The value of the enum, even if it has no name.

### TryConvert&lt;T&gt;(string, Func&lt;object, T&gt;, out T?) { #tryconvert-t-string-func-object-t-out-t }

```csharp
private bool TryConvert<T>(string name, Func<object, T> convert, out T? result)
```

Converts a value, and adds a warning if that fails.

**Type parameters**

- `T` - The type of the value.

**Parameters**

- `name` - The name of the property.
- `convert` - Converts the value.
- `result` - The value.

**Returns**

Whether there is a value.
