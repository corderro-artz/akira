namespace Vaporsoft.Akira.MacOS;

/// <summary>A device that plays or records sound.</summary>
/// <param name="Id">Identifier that stays the same when the machine restarts.</param>
/// <param name="Name">Name.</param>
/// <param name="Manufacturer">Manufacturer.</param>
public sealed record AudioDeviceInfo(string Id, string? Name, string? Manufacturer);
