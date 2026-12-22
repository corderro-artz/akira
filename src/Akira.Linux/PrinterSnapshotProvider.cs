using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="PrinterSnapshot"/> from the CUPS configuration. Needs root.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed partial class PrinterSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<PrinterSnapshot[]>(system)
{
    private const string Configuration = "/etc/cups/printers.conf";

    /// <inheritdoc />
    protected override string SourceName => Configuration;

    private protected override PrinterSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory("/etc/cups");
        var lines = (reader.System.ReadText(Configuration) ?? "").Split('\n');
        var printers = new List<PrinterSnapshot>();
        for (var i = 0; i < lines.Length; i++)
        {
            // <Printer name> or <DefaultPrinter name>, then "Key value" lines, then </Printer>.
            if (Header().Match(lines[i]) is not { Success: true } header)
                continue;

            var settings = Parse.KeyValues(
                lines.Skip(i + 1).TakeWhile(l => !l.StartsWith("</", StringComparison.Ordinal)), ' ');
            var name = header.Groups["name"].Value;
            var uri = settings.Get("DeviceURI");
            var network = uri is null ? (bool?)null : NetworkUri().IsMatch(uri);
            printers.Add(new PrinterSnapshot
            {
                Caption = name,
                Comment = settings.Get("Info"),
                Default = header.Groups["default"].Success,
                DeviceID = name,
                DriverName = settings.Get("MakeModel"),
                Local = !network,
                Location = settings.Get("Location"),
                Name = name,
                Network = network,
                // The address can contain a user name and password.
                PortName = uri is null ? null : Credentials().Replace(uri, "://"),
                PrinterStatus = settings.Get("State") switch { "Idle" => 3, "Processing" => 4, _ => null },
                Shared = settings.Get("Shared") switch { "Yes" => true, "No" => false, _ => null },
                SystemName = reader.HostName,
            });
        }

        return [.. printers];
    }

    [GeneratedRegex("^<(?<default>Default)?Printer (?<name>[^>]+)>")]
    private static partial Regex Header();

    [GeneratedRegex("^(ipps?|https?|lpd|smb|socket|dnssd)://")]
    private static partial Regex NetworkUri();

    [GeneratedRegex("://[^/@]*@")]
    private static partial Regex Credentials();
}
