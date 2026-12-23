# ElevatedHelper

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/ElevatedHelper.cs)

```csharp
internal static class ElevatedHelper
```

Starts this application a second time with administrator or root rights, and receives the snapshot it collects through a named pipe. The application itself keeps the user's rights.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Argument = "--akira-elevated-helper"` | `string` | Marks a process as the helper. The name of the pipe follows it, and then the snapshot types to collect, as a number. |
| `CommandLinesArgument = "--command-lines"` | `string` | Follows the snapshot types if process command lines are wanted. |
| `MacOSPrompt = "osascript"` | `string` | Shows the password dialog of macOS. |

## Methods

### Arguments(string, MachineSnapshotOptions) { #arguments-string-machinesnapshotoptions }

```csharp
public static string[] Arguments(string pipeName, MachineSnapshotOptions options)
```

Returns the arguments that make this application run as the helper.

**Parameters**

- `pipeName` - The pipe that the helper sends the snapshot to.
- `options` - What the application collects.

**Returns**

The arguments, without the application itself.

### NewPipeName() { #newpipename }

```csharp
public static string NewPipeName()
```

Returns a new name. It is a full path except on Windows, because the helper may have a different directory for temporary files.

**Returns**

The name.

### Prompt() { #prompt }

```csharp
private static string? Prompt()
```

Returns the program that asks for the password: in the terminal if there is one, or else on the desktop. `null` on Windows, which has its own prompt, and if there is neither.

**Returns**

The name of the program.

### ReceiveAsync(ProcessStartInfo, string, CancellationToken) { #receiveasync-processstartinfo-string-cancellationtoken }

```csharp
public static Task<MachineSnapshot?> ReceiveAsync(ProcessStartInfo start, string pipeName, CancellationToken cancellationToken)
```

Starts the helper and returns the snapshot it sends, or `null` if it ends without sending one.

**Parameters**

- `start` - How to start the helper.
- `pipeName` - The pipe that the helper sends the snapshot to.
- `cancellationToken` - Stops waiting for the helper.

**Returns**

The snapshot of the helper, or `null`.

### RequestAsync(MachineSnapshotOptions, CancellationToken) { #requestasync-machinesnapshotoptions-cancellationtoken }

```csharp
public static Task<MachineSnapshot?> RequestAsync(MachineSnapshotOptions options, CancellationToken cancellationToken)
```

Asks the user for elevated rights and returns what the helper collected, or `null` if the user declined or there is nobody to ask.

**Parameters**

- `options` - What the application collects.
- `cancellationToken` - Stops waiting for the helper.

**Returns**

The snapshot of the helper, or `null`.

### SendAsync(MachineSnapshot, string, CancellationToken) { #sendasync-machinesnapshot-string-cancellationtoken }

```csharp
public static Task SendAsync(MachineSnapshot snapshot, string pipeName, CancellationToken cancellationToken)
```

Sends a snapshot to the application that started this helper.

**Parameters**

- `snapshot` - The snapshot.
- `pipeName` - The pipe that the application reads.
- `cancellationToken` - Stops sending.

**Returns**

A task that ends when the snapshot is sent.

### StartInfo(string?, string, string, string[], string?) { #startinfo-string-string-string-string-string }

```csharp
public static ProcessStartInfo StartInfo(string? prompt, string processPath, string application, string[] arguments, string? dotnetRoot)
```

Describes how to start the helper.

**Parameters**

- `prompt` - The program that asks for the password, or `null` on Windows.
- `processPath` - The running program: the application, or the dotnet command.
- `application` - The application, as given on the command line.
- `arguments` - The arguments for the helper.
- `dotnetRoot` - Where the .NET runtime is, if the user has set it.

**Returns**

What to start.

### TryParse(string[], out string, out MachineSnapshotOptions) { #tryparse-string-out-string-out-machinesnapshotoptions }

```csharp
public static bool TryParse(string[] commandLine, out string pipeName, out MachineSnapshotOptions options)
```

Reads the arguments of the helper. Returns `false` if this is a normal start.

**Parameters**

- `commandLine` - The command line, starting with the application itself.
- `pipeName` - The pipe to send the snapshot to.
- `options` - The options the application collects with.

**Returns**

Whether this process is the helper.
