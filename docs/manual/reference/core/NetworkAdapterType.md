---
hide:
  - toc
---

# NetworkAdapterType

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/NetworkAdapterType.cs)

```csharp
public enum NetworkAdapterType
```

The network technology of an adapter.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Ethernet` | Ethernet (802.3). Windows also reports it for most wireless adapters. |
| `1` | `TokenRing` | Token Ring (802.5). |
| `2` | `Fddi` | Fiber Distributed Data Interface. |
| `3` | `Wan` | A wide area network. |
| `4` | `LocalTalk` | LocalTalk. |
| `5` | `EthernetDix` | Ethernet with the DIX header format. |
| `6` | `Arcnet` | ARCNET. |
| `7` | `Arcnet8782` | ARCNET (878.2). |
| `8` | `Atm` | Asynchronous Transfer Mode. |
| `9` | `Wireless` | A wireless network. |
| `10` | `InfraredWireless` | A wireless network over infrared light. |
| `11` | `Bpc` | Broadcast PC architecture. |
| `12` | `CoWan` | A connection-oriented wide area network. |
| `13` | `Firewire` | FireWire (IEEE 1394). |
