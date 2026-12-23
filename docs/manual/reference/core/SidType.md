---
hide:
  - toc
---

# SidType

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/SidType.cs)

```csharp
public enum SidType
```

What a security identifier (SID) stands for.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `User` | A user. |
| `2` | `Group` | A group. |
| `3` | `Domain` | A domain. |
| `4` | `Alias` | An alias, such as a local group. |
| `5` | `WellKnownGroup` | A group that every Windows has. |
| `6` | `DeletedAccount` | An account that was deleted. |
| `7` | `Invalid` | The identifier is not valid. |
| `8` | `Unknown` | The type is not known. |
| `9` | `Computer` | A computer. |
