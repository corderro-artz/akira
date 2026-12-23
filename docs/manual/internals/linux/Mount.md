# Mount

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Mount.cs)

```csharp
internal sealed record Mount
```

A mounted file system.

## Constructors

### Mount(string, string, string, bool, bool) { #mount-string-string-string-bool-bool }

```csharp
public Mount(string Device, string Path, string FileSystem, bool ReadOnly, bool Remote)
```

**Parameters**

- `Device` - The device or the address of the share.
- `Path` - Where it is mounted.
- `FileSystem` - The type of the file system, such as `ext4`.
- `ReadOnly` - Whether it can only be read.
- `Remote` - Whether it is on a server.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Device` | `string` | The device or the address of the share. |
| `FileSystem` | `string` | The type of the file system, such as `ext4`. |
| `Path` | `string` | Where it is mounted. |
| `ReadOnly` | `bool` | Whether it can only be read. |
| `Remote` | `bool` | Whether it is on a server. |
