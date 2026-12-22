namespace Vaporsoft.Akira.Linux;

internal sealed record Account(string Name, string Id, string Comment, string Home);

/// <summary>Local user accounts, from /etc/passwd.</summary>
internal static class Accounts
{
    public const string Source = "/etc/passwd";

    public static IEnumerable<Account> Read(LinuxReader reader) =>
        from line in reader.Lines(Source)
        // name:password:uid:gid:comment:home:shell
        let fields = line.Split(':')
        where fields.Length == 7
        select new Account(fields[0], fields[2], fields[4], fields[5]);
}
