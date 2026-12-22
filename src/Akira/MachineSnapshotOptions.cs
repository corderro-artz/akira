namespace Vaporsoft.Akira;

/// <summary>
/// Controls whether a <see cref="MachineSnapshot"/> includes values that often hold secrets,
/// such as passwords and access tokens. A value that is left out is <c>null</c>.
/// </summary>
public sealed class MachineSnapshotOptions
{
    /// <summary>
    /// Whether to include the values of environment variables. Names are always included.
    /// Default: <c>true</c>.
    /// </summary>
    public bool IncludeEnvironmentValues { get; init; } = true;

    /// <summary>
    /// Whether to include the full command line of each process. Default: <c>false</c>.
    /// </summary>
    public bool IncludeProcessCommandLines { get; init; }
}
