---
hide:
  - toc
---

# ChassisState

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/ChassisState.cs)

```csharp
public enum ChassisState
```

The state of the case, its power supply or its temperature when the computer last started.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `Other` | Another state. |
| `2` | `Unknown` | The state is not known. |
| `3` | `Safe` | Everything was in order. |
| `4` | `Warning` | There was a warning. |
| `5` | `Critical` | The state was critical. |
| `6` | `NonRecoverable` | The state could not be recovered. |
