# ProcessInfo

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/IMacOSSystem.cs)

```csharp
public sealed record ProcessInfo
```

A running process.

## Constructors

### ProcessInfo(int, int, string) { #processinfo-int-int-string }

```csharp
public ProcessInfo(int Id, int ParentId, string Name)
```

**Parameters**

- `Id` - Process ID.
- `ParentId` - ID of the process that started it.
- `Name` - File name of the program. The kernel can cut it to 16 characters.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Arguments` | `IReadOnlyList<string>?` | Command line, starting with the program. `null` if not asked for, or not allowed. |
| `Id` | `int` | Process ID. |
| `Name` | `string` | File name of the program. The kernel can cut it to 16 characters. |
| `ParentId` | `int` | ID of the process that started it. |
| `Path` | `string?` | Full path of the program. |
| `SessionId` | `int?` | Session ID. |
| `Started` | `DateTimeOffset?` | When it started. |
| `Usage` | [`ProcessUsage?`](ProcessUsage.md) | Resource use, or `null` if the current user may not read it. |
| `UserId` | `uint?` | ID of the user it runs as. |
