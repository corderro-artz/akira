using System.ComponentModel;
using System.Diagnostics;
using System.IO.Pipes;
using System.Text.Json;

namespace Vaporsoft.Akira;

/// <summary>
/// Starts this application a second time with administrator or root rights, and receives the
/// snapshot it collects through a named pipe. The application itself keeps the user's rights.
/// </summary>
internal static class ElevatedHelper
{
    /// <summary>
    /// Marks a process as the helper. The name of the pipe follows it, and then the snapshot types
    /// to collect, as a number.
    /// </summary>
    public const string Argument = "--akira-elevated-helper";

    /// <summary>Follows the snapshot types if process command lines are wanted.</summary>
    private const string CommandLinesArgument = "--command-lines";

    /// <summary>Shows the password dialog of macOS.</summary>
    private const string MacOSPrompt = "osascript";

    /// <summary>
    /// Asks the user for elevated rights and returns what the helper collected, or <c>null</c>
    /// if the user declined or there is nobody to ask.
    /// </summary>
    /// <param name="options">What the application collects.</param>
    /// <param name="cancellationToken">Stops waiting for the helper.</param>
    /// <returns>The snapshot of the helper, or <c>null</c>.</returns>
    public static async Task<MachineSnapshot?> RequestAsync(
        MachineSnapshotOptions options, CancellationToken cancellationToken)
    {
        var prompt = Prompt();
        var canAsk = OperatingSystem.IsWindows() ? Environment.UserInteractive : prompt is not null;
        if (!canAsk || Environment.ProcessPath is not { } path)
            return null;

        var pipeName = NewPipeName();
        var start = StartInfo(
            prompt, path, Environment.GetCommandLineArgs()[0], Arguments(pipeName, options),
            Environment.GetEnvironmentVariable("DOTNET_ROOT"));
        return await ReceiveAsync(start, pipeName, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Returns the arguments that make this application run as the helper.</summary>
    /// <param name="pipeName">The pipe that the helper sends the snapshot to.</param>
    /// <param name="options">What the application collects.</param>
    /// <returns>The arguments, without the application itself.</returns>
    public static string[] Arguments(string pipeName, MachineSnapshotOptions options) =>
        options.IncludeProcessCommandLines
            ? [Argument, pipeName, options.Types.ToString("D"), CommandLinesArgument]
            : [Argument, pipeName, options.Types.ToString("D")];

    /// <summary>Reads the arguments of the helper. Returns <c>false</c> if this is a normal start.</summary>
    /// <param name="commandLine">The command line, starting with the application itself.</param>
    /// <param name="pipeName">The pipe to send the snapshot to.</param>
    /// <param name="options">The options the application collects with.</param>
    /// <returns>Whether this process is the helper.</returns>
    public static bool TryParse(string[] commandLine, out string pipeName, out MachineSnapshotOptions options)
    {
        var types = SnapshotTypes.None;
        var isHelper = commandLine.Length > 3 && commandLine[1] == Argument
            && Enum.TryParse(commandLine[3], out types);
        pipeName = isHelper ? commandLine[2] : "";
        options = new MachineSnapshotOptions
        {
            Types = types,
            IncludeProcessCommandLines = isHelper && commandLine.Contains(CommandLinesArgument),
        };
        return isHelper;
    }

    /// <summary>
    /// Returns a new name. It is a full path except on Windows, because the helper may have a
    /// different directory for temporary files.
    /// </summary>
    /// <returns>The name.</returns>
    public static string NewPipeName()
    {
        var name = $"akira-{Guid.NewGuid():N}";
        return OperatingSystem.IsWindows() ? name : Path.Combine(Path.GetTempPath(), name);
    }

    /// <summary>Describes how to start the helper.</summary>
    /// <param name="prompt">The program that asks for the password, or <c>null</c> on Windows.</param>
    /// <param name="processPath">The running program: the application, or the dotnet command.</param>
    /// <param name="application">The application, as given on the command line.</param>
    /// <param name="arguments">The arguments for the helper.</param>
    /// <param name="dotnetRoot">Where the .NET runtime is, if the user has set it.</param>
    /// <returns>What to start.</returns>
    public static ProcessStartInfo StartInfo(
        string? prompt, string processPath, string application, string[] arguments, string? dotnetRoot)
    {
        if (Path.GetFileNameWithoutExtension(processPath) == "dotnet")
            arguments = [application, .. arguments];

        if (prompt is null)
        {
            return new ProcessStartInfo(processPath, arguments)
            {
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden,
            };
        }

        // The prompts clear the environment, and the application may need this to find its runtime.
        string[] environment = dotnetRoot is null ? [] : ["env", $"DOTNET_ROOT={dotnetRoot}"];
        string[] command = [.. environment, processPath, .. arguments];
        if (prompt == MacOSPrompt)
        {
            // The dialog takes one shell command, so every part is quoted.
            var quoted = command.Select(part => $"'{part.Replace("'", @"'\''")}'");
            command =
            [
                "-e", "on run argv",
                "-e", "do shell script (item 1 of argv) with administrator privileges",
                "-e", "end run",
                string.Join(' ', quoted),
            ];
        }

        return new ProcessStartInfo(prompt, command);
    }

    /// <summary>
    /// Starts the helper and returns the snapshot it sends, or <c>null</c> if it ends without
    /// sending one.
    /// </summary>
    /// <param name="start">How to start the helper.</param>
    /// <param name="pipeName">The pipe that the helper sends the snapshot to.</param>
    /// <param name="cancellationToken">Stops waiting for the helper.</param>
    /// <returns>The snapshot of the helper, or <c>null</c>.</returns>
    public static async Task<MachineSnapshot?> ReceiveAsync(
        ProcessStartInfo start, string pipeName, CancellationToken cancellationToken)
    {
        using var pipe = new NamedPipeServerStream(
            pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(pipeName, UnixFileMode.UserRead | UnixFileMode.UserWrite);

        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        try
        {
            using var process = Process.Start(start);
            if (process is null)
                return null;

            var connected = pipe.WaitForConnectionAsync(stop.Token);
            await Task.WhenAny(connected, process.WaitForExitAsync(stop.Token)).ConfigureAwait(false);
            // The helper may have sent a small snapshot and ended just before the connection is seen.
            if (!connected.IsCompleted)
                stop.CancelAfter(TimeSpan.FromSeconds(1));

            await connected.ConfigureAwait(false);
            return await JsonSerializer.DeserializeAsync(
                pipe, AkiraJsonContext.Default.MachineSnapshot, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested &&
            ex is Win32Exception or OperationCanceledException or IOException or JsonException)
        {
            // Declined on Windows, declined elsewhere, or the helper failed.
            return null;
        }
        finally
        {
            await stop.CancelAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Sends a snapshot to the application that started this helper.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="pipeName">The pipe that the application reads.</param>
    /// <param name="cancellationToken">Stops sending.</param>
    /// <returns>A task that ends when the snapshot is sent.</returns>
    public static async Task SendAsync(
        MachineSnapshot snapshot, string pipeName, CancellationToken cancellationToken)
    {
        using var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.Out, PipeOptions.Asynchronous);
        await pipe.ConnectAsync(TimeSpan.FromSeconds(10), cancellationToken).ConfigureAwait(false);
        await JsonSerializer.SerializeAsync(
            pipe, snapshot, AkiraJsonContext.Default.MachineSnapshot, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Returns the program that asks for the password: in the terminal if there is one, or else on
    /// the desktop. <c>null</c> on Windows, which has its own prompt, and if there is neither.
    /// </summary>
    /// <returns>The name of the program.</returns>
    private static string? Prompt()
    {
        if (OperatingSystem.IsWindows())
            return null;
        if (!Console.IsInputRedirected)
            return "sudo";
        if (OperatingSystem.IsMacOS())
            return MacOSPrompt;

        var desktop = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY")
            ?? Environment.GetEnvironmentVariable("DISPLAY");
        return string.IsNullOrEmpty(desktop) ? null : "pkexec";
    }
}
