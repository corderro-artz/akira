---
hide:
  - toc
---

# DataExecutionPreventionPolicy

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/DataExecutionPreventionPolicy.cs)

```csharp
public enum DataExecutionPreventionPolicy
```

Which programs Windows protects with Data Execution Prevention.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `AlwaysOff` | None. |
| `1` | `AlwaysOn` | All. |
| `2` | `OptIn` | Only Windows itself, and programs that ask for it. |
| `3` | `OptOut` | All, except those that an administrator excluded. |
