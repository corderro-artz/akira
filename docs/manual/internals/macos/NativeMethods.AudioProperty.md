# NativeMethods.AudioProperty

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/NativeMethods.cs)

```csharp
public readonly record struct NativeMethods.AudioProperty
```

A property of a sound device (AudioObjectPropertyAddress).

## Constructors

### AudioProperty(uint, uint, uint) { #audioproperty-uint-uint-uint }

```csharp
public AudioProperty(uint Selector, uint Scope, uint Element)
```

**Parameters**

- `Selector` - Which property.
- `Scope` - Whether it is about input, output or the whole device.
- `Element` - The channel, or 0 for all.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Element` | `uint` | The channel, or 0 for all. |
| `Scope` | `uint` | Whether it is about input, output or the whole device. |
| `Selector` | `uint` | Which property. |
