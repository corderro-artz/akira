namespace Vaporsoft.Akira.MacOS;

/// <summary>A user account.</summary>
/// <param name="Name">Account name.</param>
/// <param name="Id">User ID.</param>
/// <param name="FullName">Full name.</param>
/// <param name="Home">Home directory.</param>
public sealed record UserInfo(string Name, uint Id, string FullName, string Home);
