namespace Vaporsoft.Akira.MacOS;

/// <summary>A device or driver in the IOKit registry.</summary>
/// <param name="Name">Name of the entry.</param>
/// <param name="ClassName">Class of the driver object.</param>
/// <param name="Properties">
/// Values by key. Each is a <see cref="string"/>, <see cref="bool"/>, <see cref="long"/>,
/// <see cref="double"/>, <see cref="DateTime"/>, byte array, object array, or a dictionary like this one.
/// </param>
/// <param name="Parent">The device or driver that provides this one, or <c>null</c> at the top.</param>
public sealed record RegistryEntry(
    string Name, string ClassName, IReadOnlyDictionary<string, object?> Properties, RegistryEntry? Parent = null);
