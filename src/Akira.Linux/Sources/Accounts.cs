namespace Vaporsoft.Akira.Linux;

/// <summary>Local user accounts, from /etc/passwd.</summary>
internal static class Accounts
{
    /// <summary>The file with the accounts.</summary>
    public const string Source = "/etc/passwd";

    /// <summary>Reads all accounts, also those of services.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>The accounts.</returns>
    public static IEnumerable<Account> Read(LinuxReader reader) =>
        from line in reader.Lines(Source)
        // name:password:uid:gid:comment:home:shell
        let fields = line.Split(':')
        where fields.Length == 7
        select new Account(fields[0], fields[2], fields[4], fields[5]);
}
