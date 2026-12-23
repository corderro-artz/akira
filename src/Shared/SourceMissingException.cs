namespace Vaporsoft.Akira.Shared;

/// <summary>The system does not provide the source a provider needs.</summary>
/// <param name="source">The missing path.</param>
internal sealed class SourceMissingException(string source)
    : Exception($"{source} is not available on this system.");
