# UserInfo

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/IMacOSSystem.cs)

```csharp
public sealed record UserInfo
```

A user account.

## Constructors

### UserInfo(string, uint, string, string) { #userinfo-string-uint-string-string }

```csharp
public UserInfo(string Name, uint Id, string FullName, string Home)
```

**Parameters**

- `Name` - Account name.
- `Id` - User ID.
- `FullName` - Full name.
- `Home` - Home directory.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FullName` | `string` | Full name. |
| `Home` | `string` | Home directory. |
| `Id` | `uint` | User ID. |
| `Name` | `string` | Account name. |
