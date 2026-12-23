# Account

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Account.cs)

```csharp
internal sealed record Account
```

A local user account.

## Constructors

### Account(string, string, string, string) { #account-string-string-string-string }

```csharp
public Account(string Name, string Id, string Comment, string Home)
```

**Parameters**

- `Name` - The user name.
- `Id` - The user ID.
- `Comment` - The full name, and sometimes more, separated by commas.
- `Home` - Full path of the home directory.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Comment` | `string` | The full name, and sometimes more, separated by commas. |
| `Home` | `string` | Full path of the home directory. |
| `Id` | `string` | The user ID. |
| `Name` | `string` | The user name. |
