---
hide:
  - toc
---

# MemoryType

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/MemoryType.cs)

```csharp
public enum MemoryType
```

The kind of memory, as WMI defines it. For DDR3 and newer it is unknown, so prefer [`SmbiosMemoryType`](SmbiosMemoryType.md).

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The kind is not known. |
| `1` | `Other` | Another kind. |
| `2` | `Dram` | DRAM. |
| `3` | `SynchronousDram` | Synchronous DRAM. |
| `4` | `CacheDram` | Cache DRAM. |
| `5` | `Edo` | EDO. |
| `6` | `Edram` | EDRAM. |
| `7` | `Vram` | VRAM. |
| `8` | `Sram` | SRAM. |
| `9` | `Ram` | RAM. |
| `10` | `Rom` | ROM. |
| `11` | `Flash` | Flash memory. |
| `12` | `Eeprom` | EEPROM. |
| `13` | `Feprom` | FEPROM. |
| `14` | `Eprom` | EPROM. |
| `15` | `Cdram` | CDRAM. |
| `16` | `ThreeDram` | 3DRAM. |
| `17` | `Sdram` | SDRAM. |
| `18` | `Sgram` | SGRAM. |
| `19` | `Rdram` | RDRAM. |
| `20` | `Ddr` | DDR. |
| `21` | `Ddr2` | DDR2. |
| `22` | `Ddr2FBDimm` | DDR2 FB-DIMM. |
| `24` | `Ddr3` | DDR3. |
| `25` | `Fbd2` | FBD2. |
