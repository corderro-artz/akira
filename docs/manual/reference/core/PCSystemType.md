---
hide:
  - toc
---

# PCSystemType

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/PCSystemType.cs)

```csharp
public enum PCSystemType
```

What kind of computer it is.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unspecified` | The manufacturer did not specify it. |
| `1` | `Desktop` | A desktop computer. |
| `2` | `Mobile` | A laptop or another portable computer. |
| `3` | `Workstation` | A workstation. |
| `4` | `EnterpriseServer` | A server for a large company. |
| `5` | `SohoServer` | A server for a small or home office. |
| `6` | `AppliancePC` | A computer for one purpose. |
| `7` | `PerformanceServer` | A server for demanding work. |
| `8` | `Slate` | A tablet. Only [`ComputerSystemSnapshot.PCSystemTypeEx`](ComputerSystemSnapshot.md#properties) reports it. |
