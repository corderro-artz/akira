---
hide:
  - toc
---

# NativeMethods.Password

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/NativeMethods.cs)

```csharp
public struct NativeMethods.Password
```

A user account (struct passwd). The texts end with zero.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AccessClass` | `byte*` | The access class, which macOS does not use. |
| `Expires` | `long` | When the account expires. |
| `FullName` | `byte*` | The full name. |
| `GroupId` | `uint` | The ID of the main group. |
| `Hash` | `byte*` | A placeholder for the password. |
| `Home` | `byte*` | Full path of the home directory. |
| `Name` | `byte*` | The user name. |
| `PasswordChanged` | `long` | When the password was changed. |
| `Shell` | `byte*` | Full path of the shell. |
| `UserId` | `uint` | The user ID. |
