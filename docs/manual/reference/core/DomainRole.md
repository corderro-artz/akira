---
hide:
  - toc
---

# DomainRole

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/DomainRole.cs)

```csharp
public enum DomainRole
```

The role of a computer in a Windows domain.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `StandaloneWorkstation` | A workstation without a domain. |
| `1` | `MemberWorkstation` | A workstation in a domain. |
| `2` | `StandaloneServer` | A server without a domain. |
| `3` | `MemberServer` | A server in a domain. |
| `4` | `BackupDomainController` | A backup domain controller. |
| `5` | `PrimaryDomainController` | The primary domain controller. |
