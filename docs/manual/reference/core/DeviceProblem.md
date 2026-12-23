---
hide:
  - toc
---

# DeviceProblem

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/DeviceProblem.cs)

```csharp
public enum DeviceProblem
```

Why a device does not work. The numbers are the error codes of the Windows Device Manager.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `None` | The device works. |
| `1` | `NotConfigured` | The device has no driver, or is not configured correctly. |
| `2` | `LoaderFailed` | Windows could not load the driver. |
| `3` | `OutOfMemory` | The driver is damaged, or the system has too little memory. |
| `4` | `WrongEntryType` | The driver or the registry is damaged. |
| `5` | `NoArbitrator` | The driver needs a resource that Windows cannot manage. |
| `6` | `BootConfigurationConflict` | The boot configuration conflicts with another device. |
| `7` | `FilterFailed` | A filter of the driver failed. |
| `8` | `LoaderNotFound` | The loader of the driver is missing. |
| `9` | `InvalidData` | The firmware reports the resources of the device incorrectly. |
| `10` | `FailedStart` | The device could not start. |
| `11` | `FailedDevice` | The device failed. |
| `12` | `ResourceConflict` | There are not enough free resources for the device. |
| `13` | `ResourcesNotVerified` | Windows could not check the resources of the device. |
| `14` | `NeedsRestart` | The device works after a restart of the computer. |
| `15` | `ReenumerationFailed` | Windows probably had a problem when it searched for devices again. |
| `16` | `PartialConfiguration` | Windows could not identify all resources of the device. |
| `17` | `UnknownResource` | The device asks for a resource type that Windows does not know. |
| `18` | `NeedsReinstall` | The driver has to be installed again. |
| `19` | `RegistryDamaged` | The configuration in the registry is incomplete or damaged. |
| `20` | `VirtualDriverFailed` | The loader for virtual device drivers failed. |
| `21` | `BeingRemoved` | Windows is removing the device. |
| `22` | `Disabled` | The device is switched off in Windows. |
| `23` | `LoaderNotReady` | The loader of the driver is not ready. |
| `24` | `NotPresent` | The device is missing, does not work, or lacks a driver. |
| `25` | `SetupIncomplete` | Windows is still setting up the device. |
| `26` | `SetupTooEarly` | Windows is still setting up the device. |
| `27` | `NoValidConfiguration` | The device has no valid resource configuration. |
| `28` | `DriverNotInstalled` | The device has no driver. |
| `29` | `DisabledByFirmware` | The firmware did not give the device its resources. |
| `30` | `InterruptConflict` | The device uses an interrupt that another device uses. |
| `31` | `AddFailed` | Windows could not load the drivers that the device needs. |
| `32` | `DriverServiceDisabled` | The service of the driver is switched off. |
| `33` | `ResourceTranslationFailed` | Windows could not find out which resources the device needs. |
| `34` | `NoSoftwareConfiguration` | The device needs to be configured by hand. |
| `35` | `MissingFromFirmwareTable` | The firmware lacks information that the device needs. |
| `36` | `InterruptTranslationFailed` | The device and the firmware disagree about the interrupt. |
| `37` | `DriverEntryFailed` | The driver could not initialize. |
| `38` | `PreviousDriverLoaded` | An older instance of the driver is still in memory. |
| `39` | `DriverLoadFailed` | The driver is damaged or missing. |
| `40` | `InvalidServiceKey` | The entry of the driver in the registry is damaged. |
| `41` | `DeviceNotFound` | The driver was loaded, but did not find the device. |
| `42` | `DuplicateDevice` | The same device is already running. |
| `43` | `FailedPostStart` | The device reported a problem and was stopped. |
| `44` | `Halted` | An application or a service stopped the device. |
| `45` | `NotConnected` | The device is not connected. |
| `46` | `SystemShutdown` | The system is shutting down. |
| `47` | `HeldForEject` | The device is ready to be removed. |
| `48` | `DriverBlocked` | The driver is blocked, because it is known to cause problems. |
| `49` | `RegistryTooLarge` | The registry has reached its largest size. |
| `50` | `SetPropertiesFailed` | Windows could not apply the properties of the device. |
| `51` | `WaitingOnDependency` | The device waits for another device to start. |
| `52` | `UnsignedDriver` | The digital signature of the driver could not be checked. |
| `53` | `UsedByDebugger` | The kernel debugger uses the device. |
| `54` | `ResetPending` | The device failed and is being reset. |
| `55` | `BlockedWhileLocked` | The device is blocked while the computer is locked. |
| `56` | `NeedsClassConfiguration` | The device class is not configured completely. |
| `57` | `GuestAssignmentFailed` | The device could not be assigned to a virtual machine. |
