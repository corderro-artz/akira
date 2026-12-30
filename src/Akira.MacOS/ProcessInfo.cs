namespace Vaporsoft.Akira.MacOS;

/// <summary>A running process.</summary>
/// <param name="Id">Process ID.</param>
/// <param name="ParentId">ID of the process that started it.</param>
/// <param name="Name">File name of the program. The kernel can cut it to 16 characters.</param>
public sealed record ProcessInfo(int Id, int ParentId, string Name)
{
    /// <summary>When it started.</summary>
    public DateTimeOffset? Started { get; init; }

    /// <summary>ID of the user it runs as.</summary>
    public uint? UserId { get; init; }

    /// <summary>Session ID.</summary>
    public int? SessionId { get; init; }

    /// <summary>Full path of the program.</summary>
    public string? Path { get; init; }

    /// <summary>Command line, starting with the program. <c>null</c> if not asked for, or not allowed.</summary>
    public IReadOnlyList<string>? Arguments { get; init; }

    /// <summary>Resource use, or <c>null</c> if the current user may not read it.</summary>
    public ProcessUsage? Usage { get; init; }
}
