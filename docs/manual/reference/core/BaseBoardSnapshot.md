---
hide:
  - toc
---

# BaseBoardSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/BaseBoardSnapshot.cs)

```csharp
public sealed class BaseBoardSnapshot
```

Snapshot of the system baseboard (motherboard). Maps to Win32_BaseBoard.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Caption` | `string?` | Short description of the baseboard. |
| `ConfigOptions` | `string[]?` | Array of configuration option strings for the baseboard jumpers and switches. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Depth` | `float?` | Depth of the baseboard in inches. |
| `Description` | `string?` | Description of the baseboard. |
| `Height` | `float?` | Height of the baseboard in inches. |
| `HostingBoard` | `bool?` | Whether the baseboard is a hosting board (i.e. a motherboard). |
| `HotSwappable` | `bool?` | Whether the baseboard is hot-swappable. |
| `InstallDate` | `DateTime?` | Date and time the baseboard was installed. |
| `Manufacturer` | `string?` | Manufacturer of the baseboard. |
| `Model` | `string?` | Model of the baseboard. |
| `Name` | `string?` | Label by which the baseboard is known. |
| `OtherIdentifyingInfo` | `string?` | Additional data beyond asset tag for identifying the baseboard. |
| `PartNumber` | `string?` | Part number assigned by the organization responsible for producing the baseboard. |
| `PoweredOn` | `bool?` | Whether the baseboard is currently powered on. |
| `Product` | `string?` | Product identifier of the baseboard. |
| `Removable` | `bool?` | Whether the baseboard is removable from the chassis. |
| `Replaceable` | `bool?` | Whether the baseboard is replaceable. |
| `RequirementsDescription` | `string?` | Free-form string describing the physical package requirements. |
| `RequiresDaughterBoard` | `bool?` | Whether the baseboard requires at least one daughter board or auxiliary card. |
| `SerialNumber` | `string?` | Manufacturer-allocated serial number of the baseboard. |
| `Sku` | `string?` | SKU number of the baseboard. |
| `SlotLayout` | `string?` | Free-form description of the slot layout on the baseboard. |
| `SpecialRequirements` | `bool?` | Whether the baseboard has special requirements that must be met. |
| `Status` | `string?` | Current status of the baseboard. |
| `Tag` | `string?` | Uniquely identifies the baseboard among other instances. |
| `Version` | `string?` | Version of the baseboard. |
| `Weight` | `float?` | Weight of the baseboard in pounds. |
| `Width` | `float?` | Width of the baseboard in inches. |
