namespace Vaporsoft.Akira.MacOS;

/// <summary>A program that launchd starts.</summary>
/// <param name="File">Full path of the property list that describes the job.</param>
/// <param name="Label">The unique name of the job.</param>
/// <param name="Program">Full path of the program, or <c>null</c> if the job starts none.</param>
/// <param name="Command">The program with its arguments.</param>
/// <param name="User">The user who runs it, or <c>null</c> for the default.</param>
/// <param name="Disabled">Whether the property list disables the job.</param>
/// <param name="StartsAutomatically">Whether it starts without being asked for.</param>
internal sealed record LaunchJob(
    string File, string Label, string? Program, string? Command, string? User, bool Disabled, bool StartsAutomatically);
