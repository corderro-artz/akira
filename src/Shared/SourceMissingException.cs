namespace Vaporsoft.Akira.Shared;

/// <summary>The system does not provide the source a provider needs.</summary>
internal sealed class SourceMissingException(string source)
    : Exception($"{source} is not available on this system.");
