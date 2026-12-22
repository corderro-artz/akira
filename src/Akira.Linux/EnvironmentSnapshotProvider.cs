namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="EnvironmentSnapshot"/> from /proc/self/environ: the variables this process
/// was started with. Those also set for all users in /etc/environment are marked as system variables.
/// </summary>
/// <param name="system">The system to read.</param>
/// <param name="includeValues">Whether to include variable values, which can contain secrets.</param>
public sealed class EnvironmentSnapshotProvider(ILinuxSystem system, bool includeValues = false)
    : LinuxSnapshotProvider<EnvironmentSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/proc/self/environ";

    private protected override EnvironmentSnapshot[] Read(LinuxReader reader)
    {
        var shared = reader.KeyValues("/etc/environment", '=');
        var variables = Parse.KeyValues((reader.Text(SourceName) ?? "").Split('\0'), '=');
        var user = variables.Get("USER");
        return [.. variables.Select(variable => new EnvironmentSnapshot
        {
            Caption = variable.Key,
            Name = variable.Key,
            SystemVariable = shared.ContainsKey(variable.Key),
            UserName = user,
            VariableValue = includeValues ? variable.Value : null,
        })];
    }
}
