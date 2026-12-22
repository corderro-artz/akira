namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="EnvironmentSnapshot"/>: the variables of this process.</summary>
/// <param name="system">The system to read.</param>
/// <param name="includeValues">Whether to include variable values, which can contain secrets.</param>
public sealed class EnvironmentSnapshotProvider(IMacOSSystem system, bool includeValues = false)
    : MacOSSnapshotProvider<EnvironmentSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "environ";

    private protected override EnvironmentSnapshot[] Read(MacOSReader reader)
    {
        var variables = reader.System.GetEnvironment();
        var user = variables.GetValueOrDefault("USER");
        return [.. variables.Select(variable => new EnvironmentSnapshot
        {
            Caption = variable.Key,
            Name = variable.Key,
            UserName = user,
            VariableValue = includeValues ? variable.Value : null,
        })];
    }
}
