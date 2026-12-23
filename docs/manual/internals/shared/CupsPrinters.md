# CupsPrinters

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/CupsPrinters.cs)

```csharp
internal static class CupsPrinters
```

Printers in the configuration of CUPS, the print system of Linux and macOS.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Configuration = "/etc/cups/printers.conf"` | `string` | Only root may read this file. |

## Methods

### Credentials() { #credentials }

```csharp
private static Regex Credentials()
```

### Header() { #header }

```csharp
private static Regex Header()
```

### NetworkUri() { #networkuri }

```csharp
private static Regex NetworkUri()
```

### Read(string?, string?) { #read-string-string }

```csharp
public static PrinterSnapshot[] Read(string? configuration, string? hostName)
```

Reads the printers from the text of the configuration.

**Parameters**

- `configuration` - The text, or `null` if there are no printers.
- `hostName` - The name of the computer.

**Returns**

The printers.
