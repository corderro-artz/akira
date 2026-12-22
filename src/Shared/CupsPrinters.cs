using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Shared;

/// <summary>Printers in the configuration of CUPS, the print system of Linux and macOS.</summary>
internal static partial class CupsPrinters
{
    /// <summary>Only root may read this file.</summary>
    public const string Configuration = "/etc/cups/printers.conf";

    /// <summary>Reads the text of the configuration, or <c>null</c> if there are no printers.</summary>
    public static PrinterSnapshot[] Read(string? configuration, string? hostName)
    {
        var lines = (configuration ?? "").Split('\n');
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
                SystemName = hostName,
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
