# Ask for elevated rights

Some values need administrator or root rights, such as serial numbers and memory modules on Linux, and the
path of other users' processes. Akira can ask the user for them:

```csharp
var collector = new MachineSnapshotCollector(new() { RequestElevation = true });

// Must come first: the application is started a second time as the elevated helper.
if (await collector.TryRunHelperAsync())
    return;

MachineSnapshot snapshot = await collector.CollectAsync();
```

Your application keeps the rights of the user. Only the short-lived helper is elevated. It reads the
protected values, sends them back, and exits. If the user declines, those values are `null`.

## How the user is asked

| Platform | How the user is asked |
| --- | --- |
| Windows | User Account Control |
| Linux and macOS, in a terminal | `sudo` |
| Linux, on a desktop | `pkexec`, from polkit |
| macOS, without a terminal | The password dialog of the system |
| No terminal or desktop, such as a service | Not asked. Run the application as administrator or root instead |

The user is not asked if the application is elevated already, or if none of the selected types needs it.
