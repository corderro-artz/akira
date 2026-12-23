# MacOSSystem

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/MacOSSystem.cs)

The internal and private members of [`MacOSSystem`](../../reference/macos/MacOSSystem.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `UsersLock` | `Lock` | Lets only one thread read the user accounts. |

## Methods

### NetworkSettings() { #networksettings }

```csharp
private static Dictionary<string, (string? DisplayName, string? Type)> NetworkSettings()
```

Reads the names that the network settings show.

**Returns**

The names and types, by the name of the interface.

### Terminated(Span&lt;byte&gt;) { #terminated-span-byte }

```csharp
private static Span<byte> Terminated(Span<byte> text)
```

Returns a text up to the zero that ends it.

**Parameters**

- `text` - The buffer with the text.

**Returns**

The text.
