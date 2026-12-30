# FileSystemSpace

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/FileSystemSpace.cs)

```csharp
public readonly record struct FileSystemSpace
```

Size of a mounted file system in bytes.

## Constructors

### FileSystemSpace(ulong, ulong) { #filesystemspace-ulong-ulong }

```csharp
public FileSystemSpace(ulong Total, ulong Free)
```

**Parameters**

- `Total` - Total size.
- `Free` - Space available to the current user.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Free` | `ulong` | Space available to the current user. |
| `Total` | `ulong` | Total size. |
