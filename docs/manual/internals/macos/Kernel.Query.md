---
hide:
  - toc
---

# Kernel.Query

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Kernel.cs)

```csharp
private delegate int Kernel.Query(byte* value, ref nuint size)
```

Asks the kernel for a value, or only for its size.

**Parameters**

- `value` - Receives the value, or null to get only the size.
- `size` - The size of the value, in bytes.

**Returns**

0, or -1 if the kernel does not have the value.
