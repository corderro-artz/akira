# Accounts

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Accounts.cs)

```csharp
internal static class Accounts
```

Local user accounts, from /etc/passwd.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Source = "/etc/passwd"` | `string` | The file with the accounts. |

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
public static IEnumerable<Account> Read(LinuxReader reader)
```

Reads all accounts, also those of services.

**Parameters**

- `reader` - Reads the file.

**Returns**

The accounts.
