# AudioDeviceInfo

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.MacOS/AudioDeviceInfo.cs)

```csharp
public sealed record AudioDeviceInfo
```

A device that plays or records sound.

## Constructors

### AudioDeviceInfo(string, string?, string?) { #audiodeviceinfo-string-string-string }

```csharp
public AudioDeviceInfo(string Id, string? Name, string? Manufacturer)
```

**Parameters**

- `Id` - Identifier that stays the same when the machine restarts.
- `Name` - Name.
- `Manufacturer` - Manufacturer.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Id` | `string` | Identifier that stays the same when the machine restarts. |
| `Manufacturer` | `string?` | Manufacturer. |
| `Name` | `string?` | Name. |
