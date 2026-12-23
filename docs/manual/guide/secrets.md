# Protect secrets

Environment variables and command lines often contain passwords or tokens. By default, a snapshot contains
the names of environment variables without their values, and processes without their command lines.

Include either one only if you need it:

```csharp
var collector = new MachineSnapshotCollector(new()
{
    IncludeEnvironmentValues = true,
    IncludeProcessCommandLines = true,
});
```

!!! warning "A snapshot identifies a machine and its users"

    It contains user names, serial numbers, network addresses and the list of running programs. Store and
    send it as you would other personal data.
