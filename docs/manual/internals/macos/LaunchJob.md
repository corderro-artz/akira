# LaunchJob

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/LaunchJob.cs)

```csharp
internal sealed record LaunchJob
```

A program that launchd starts.

## Constructors

### LaunchJob(string, string, string?, string?, string?, bool, bool) { #launchjob-string-string-string-string-string-bool-bool }

```csharp
public LaunchJob(string File, string Label, string? Program, string? Command, string? User, bool Disabled, bool StartsAutomatically)
```

**Parameters**

- `File` - Full path of the property list that describes the job.
- `Label` - The unique name of the job.
- `Program` - Full path of the program, or `null` if the job starts none.
- `Command` - The program with its arguments.
- `User` - The user who runs it, or `null` for the default.
- `Disabled` - Whether the property list disables the job.
- `StartsAutomatically` - Whether it starts without being asked for.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Command` | `string?` | The program with its arguments. |
| `Disabled` | `bool` | Whether the property list disables the job. |
| `File` | `string` | Full path of the property list that describes the job. |
| `Label` | `string` | The unique name of the job. |
| `Program` | `string?` | Full path of the program, or `null` if the job starts none. |
| `StartsAutomatically` | `bool` | Whether it starts without being asked for. |
| `User` | `string?` | The user who runs it, or `null` for the default. |
