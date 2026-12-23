---
hide:
  - toc
---

# IgmpLevel

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/IgmpLevel.cs)

```csharp
public enum IgmpLevel
```

How far a network connection supports multicast.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `None` | No multicast. |
| `1` | `Multicast` | IP multicast. |
| `2` | `MulticastAndIgmp` | IP multicast and IGMP. |
