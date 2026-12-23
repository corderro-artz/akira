---
hide:
  - toc
---

# AkiraJsonContext

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/AkiraJsonContext.cs)

```csharp
public class AkiraJsonContext : JsonSerializerContext
```

Source-generated JSON serialization context for all Akira snapshot types. Enables AOT-compatible (de)serialization without runtime reflection.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Default` | `AkiraJsonContext` | The default `JsonSerializerContext` associated with a default `JsonSerializerOptions` instance. |
