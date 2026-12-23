---
hide:
  - toc
---

# UserAccountSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/UserAccountSnapshot.cs)

```csharp
public sealed class UserAccountSnapshot
```

Snapshot of a user account. Maps to Win32_UserAccount.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AccountType` | `uint?` | Flags that describe the characteristics of the account (bitmap). |
| `Caption` | `string?` | Short description in DOMAIN\Name format. |
| `Description` | `string?` | Description of the user account. |
| `Disabled` | `bool?` | Whether the account is disabled. |
| `Domain` | `string?` | Name of the Windows domain the account belongs to. |
| `FullName` | `string?` | Full name of the local user. |
| `InstallDate` | `DateTime?` | Date and time the account was installed. |
| `LocalAccount` | `bool?` | Whether this is a local account (true) or a domain account (false). |
| `Lockout` | `bool?` | Whether the account is locked out. |
| `Name` | `string?` | Name of the user account. |
| `PasswordChangeable` | `bool?` | Whether the password can be changed. |
| `PasswordExpires` | `bool?` | Whether the password expires. |
| `PasswordRequired` | `bool?` | Whether a password is required. |
| `Sid` | `string?` | Security identifier (SID) for the account. |
| `SidType` | [`SidType?`](SidType.md) | What the security identifier stands for. |
| `Status` | `string?` | Current status of the user account. |
