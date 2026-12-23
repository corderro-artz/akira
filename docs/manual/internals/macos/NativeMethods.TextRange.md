# NativeMethods.TextRange

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/NativeMethods.cs)

```csharp
public readonly record struct NativeMethods.TextRange
```

A part of a text (CFRange).

## Constructors

### TextRange(nint, nint) { #textrange-nint-nint }

```csharp
public TextRange(nint Location, nint Length)
```

**Parameters**

- `Location` - The position of the first character.
- `Length` - The number of characters.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Length` | `nint` | The number of characters. |
| `Location` | `nint` | The position of the first character. |
