namespace Vaporsoft.Akira.Linux;

/// <summary>One physical processor.</summary>
/// <param name="Id">The number of the processor.</param>
/// <param name="Processors">The /proc/cpuinfo entry of each logical processor in it.</param>
internal sealed record CpuPackage(string Id, IReadOnlyList<Dictionary<string, string>> Processors)
{
    /// <summary>The features, which x86 calls flags.</summary>
    private readonly HashSet<string> _flags =
        [.. (Processors[0].Get("flags") ?? Processors[0].Get("Features") ?? "").Split(' ')];

    /// <summary>Returns a value of the first logical processor, because they all have the same.</summary>
    /// <param name="key">The name of the value, such as <c>model name</c>.</param>
    public string? this[string key] => Processors[0].Get(key);

    /// <summary>Returns whether the processor has a feature.</summary>
    /// <param name="flag">The name that the kernel uses.</param>
    /// <returns>Whether it has the feature.</returns>
    public bool HasFlag(string flag) => _flags.Contains(flag);
}
