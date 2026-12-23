# Convert to JSON

```csharp
string json = snapshot.ToJson();
MachineSnapshot copy = MachineSnapshot.FromJson(json);
```

Names are in camelCase, properties that are `null` are left out, and codes are numbers.

## Other types

[`AkiraJsonContext`](../reference/core/AkiraJsonContext.md) has the serialization code for every snapshot
type and its result. Use it to convert a single type, or to write to a stream:

```csharp
using System.Text.Json;

string json = JsonSerializer.Serialize(result, AkiraJsonContext.Default.SnapshotResultProcessorSnapshotArray);

await using var file = File.Create("machine.json");
await JsonSerializer.SerializeAsync(file, snapshot, AkiraJsonContext.Default.MachineSnapshot);
```

The code is generated when Akira is built, so it needs no reflection and works with
[Native AOT](native-aot.md).
