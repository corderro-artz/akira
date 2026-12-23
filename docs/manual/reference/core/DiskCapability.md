---
hide:
  - toc
---

# DiskCapability

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/DiskCapability.cs)

```csharp
public enum DiskCapability
```

What a disk drive can do.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The capabilities are not known. |
| `1` | `Other` | Another capability. |
| `2` | `SequentialAccess` | Reads and writes in sequence. |
| `3` | `RandomAccess` | Reads and writes anywhere. |
| `4` | `SupportsWriting` | Can be written. |
| `5` | `Encryption` | Encrypts data. |
| `6` | `Compression` | Compresses data. |
| `7` | `SupportsRemovableMedia` | Uses media that can be removed. |
| `8` | `ManualCleaning` | Has to be cleaned by hand. |
| `9` | `AutomaticCleaning` | Cleans itself. |
| `10` | `SmartNotification` | Reports expected failures through SMART. |
| `11` | `SupportsDualSidedMedia` | Uses media with two sides. |
| `12` | `EjectWithoutDismount` | Can eject media that are still mounted. |
