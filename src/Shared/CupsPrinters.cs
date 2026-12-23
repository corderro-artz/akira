using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Shared;

/// <summary>Printers in the configuration of CUPS, the print system of Linux and macOS.</summary>
internal static partial class CupsPrinters
{
    /// <summary>Only root may read this file.</summary>
    public const string Configuration = "/etc/cups/printers.conf";

    /// <summary>Reads the printers from the text of the configuration.</summary>
    /// <param name="configuration">The text, or <c>null</c> if there are no printers.</param>
    /// <param name="hostName">The name of the computer.</param>
    /// <returns>The printers.</returns>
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
                DeviceId = name,
                DriverName = settings.Get("MakeModel"),
                Local = !network,
                Location = settings.Get("Location"),
                Name = name,
                Network = network,
                // The address can contain a user name and password.
                PortName = uri is null ? null : Credentials().Replace(uri, "://"),
                PrinterStatus = settings.Get("State") switch { "Idle" => PrinterStatus.Idle, "Processing" => PrinterStatus.Printing, _ => null },
                Shared = settings.Get("Shared") switch { "Yes" => true, "No" => false, _ => null },
                SystemName = hostName,
            });
        }

        return [.. printers];
    }

    /// <summary>Matches the line that starts a printer, such as <c>&lt;DefaultPrinter Office></c>.</summary>
    /// <returns>The expression, with the groups <c>default</c> and <c>name</c>.</returns>
    [GeneratedRegex("^<(?<default>Default)?Printer (?<name>[^>]+)>")]
    private static partial Regex Header();

    /// <summary>Matches the address of a printer in the network.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("^(ipps?|https?|lpd|smb|socket|dnssd)://")]
    private static partial Regex NetworkUri();

    /// <summary>Matches the user name and password in an address.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("://[^/@]*@")]
    private static partial Regex Credentials();
}
