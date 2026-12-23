---
hide:
  - toc
---

# StorageAccess

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/StorageAccess.cs)

```csharp
public enum StorageAccess
```

How a disk or volume can be accessed.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The access is not known. |
| `1` | `Readable` | It can only be read. |
| `2` | `Writable` | It can only be written. |
| `3` | `ReadWrite` | It can be read and written. |
| `4` | `WriteOnce` | It can be written once. |
