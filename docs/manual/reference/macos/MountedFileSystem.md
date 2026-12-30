# MountedFileSystem

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/MountedFileSystem.cs)

```csharp
public sealed record MountedFileSystem
```

A mounted file system.

## Constructors

### MountedFileSystem(string, string, string) { #mountedfilesystem-string-string-string }

```csharp
public MountedFileSystem(string Device, string Path, string FileSystem)
```

**Parameters**

- `Device` - What is mounted, such as `/dev/disk1s1` or the address of a share.
- `Path` - Where it is mounted.
- `FileSystem` - Type, such as `apfs`.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BlockSize` | `ulong` | Block size in bytes. |
| `Device` | `string` | What is mounted, such as `/dev/disk1s1` or the address of a share. |
| `FileSystem` | `string` | Type, such as `apfs`. |
| `Free` | `ulong` | Space available to the current user in bytes. |
| `Hidden` | `bool` | Whether macOS hides it from the user, as it does for its own volumes. |
| `Local` | `bool` | Whether it is on this machine, and not on a server. |
| `Path` | `string` | Where it is mounted. |
| `ReadOnly` | `bool` | Whether files can only be read. |
| `Total` | `ulong` | Total size in bytes. |
| `VolumeId` | `string?` | Volume UUID, or `null` if it has none or is on a server. |
| `VolumeName` | `string?` | Volume name, or `null` if it has none or is on a server. |
