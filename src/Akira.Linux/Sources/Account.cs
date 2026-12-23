namespace Vaporsoft.Akira.Linux;

/// <summary>A local user account.</summary>
/// <param name="Name">The user name.</param>
/// <param name="Id">The user ID.</param>
/// <param name="Comment">The full name, and sometimes more, separated by commas.</param>
/// <param name="Home">Full path of the home directory.</param>
internal sealed record Account(string Name, string Id, string Comment, string Home);
