---
hide:
  - toc
---

# BiosSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/BiosSnapshot.cs)

```csharp
public sealed class BiosSnapshot
```

Snapshot of the system BIOS. Maps to Win32_BIOS.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BiosCharacteristics` | `ushort[]?` | Array of BIOS characteristics supported by the system (SMBIOS Type 0 offset 12h). |
| `BiosVersion` | `string[]?` | Array of the complete system BIOS version information. |
| `BuildNumber` | `string?` | Internal identifier for the compiled binary of the BIOS software element. |
| `Caption` | `string?` | Short description of the BIOS. |
| `CodeSet` | `string?` | Character set or encoding used by the BIOS manufacturer. |
| `CurrentLanguage` | `string?` | Name of the current BIOS language. |
| `Description` | `string?` | Description of the BIOS. |
| `EmbeddedControllerMajorVersion` | `byte?` | Major version of the embedded controller firmware. |
| `EmbeddedControllerMinorVersion` | `byte?` | Minor version of the embedded controller firmware. |
| `IdentificationCode` | `string?` | Manufacturer's identifier for the BIOS. |
| `InstallableLanguages` | `ushort?` | Number of installable languages available for the BIOS. |
| `InstallDate` | `DateTime?` | Date and time the BIOS was installed. |
| `LanguageEdition` | `string?` | Language edition of the BIOS firmware. |
| `ListOfLanguages` | `string[]?` | Array of installable language names available for the BIOS. |
| `Manufacturer` | `string?` | Manufacturer of the BIOS. |
| `Name` | `string?` | Name used to identify the BIOS. |
| `OtherTargetOS` | `string?` | Records manufacturer and operating system type for a BIOS targeted for a different OS. |
| `PrimaryBios` | `bool?` | Whether this is the primary BIOS of the computer system. |
| `ReleaseDate` | `DateOnly?` | Release date of the BIOS. |
| `SerialNumber` | `string?` | Assigned serial number of the BIOS. |
| `SmbiosBiosVersion` | `string?` | BIOS version as reported by SMBIOS. |
| `SmbiosMajorVersion` | `ushort?` | SMBIOS major version number. |
| `SmbiosMinorVersion` | `ushort?` | SMBIOS minor version number. |
| `SmbiosPresent` | `bool?` | Whether the SMBIOS is available on the computer system. |
| `SoftwareElementId` | `string?` | Identifier for the BIOS software element. |
| `SoftwareElementState` | `ushort?` | State of the BIOS software element (0 = deployable, 1 = installable, 2 = executable, 3 = running). |
| `Status` | `string?` | Current status of the BIOS. |
| `SystemBiosMajorVersion` | `byte?` | Major version of the system BIOS. |
| `SystemBiosMinorVersion` | `byte?` | Minor version of the system BIOS. |
| `TargetOperatingSystem` | `ushort?` | Target operating system identifier. |
| `Version` | `string?` | Version of the BIOS (includes both major and minor version numbers). |
