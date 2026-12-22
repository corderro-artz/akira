using System.Diagnostics;

namespace Vaporsoft.Akira.Tests;

public class ElevatedHelperTests
{
    private static readonly string[] HelperArguments = [ElevatedHelper.Argument, "pipe name"];

    /// <summary>Runs for a moment and never connects, as when the user declines.</summary>
    private static ProcessStartInfo OtherProgram => new("dotnet", ["--version"]) { RedirectStandardOutput = true };

    [Fact]
    public void Windows_starts_the_helper_through_user_account_control()
    {
        var start = ElevatedHelper.StartInfo(null, @"C:\app\tool.exe", @"C:\app\tool.dll", HelperArguments, null);

        Assert.Equal(@"C:\app\tool.exe", start.FileName);
        Assert.Equal("runas", start.Verb);
        Assert.True(start.UseShellExecute);
        Assert.Equal(ProcessWindowStyle.Hidden, start.WindowStyle);
        Assert.Equal(HelperArguments, start.ArgumentList);
    }

    [Theory]
    [InlineData("sudo")]
    [InlineData("pkexec")]
    public void Linux_starts_the_helper_through_a_password_prompt(string prompt)
    {
        var start = ElevatedHelper.StartInfo(prompt, "/opt/tool", "/opt/tool", HelperArguments, null);

        Assert.Equal(prompt, start.FileName);
        Assert.False(start.UseShellExecute);
        Assert.Equal(["/opt/tool", .. HelperArguments], start.ArgumentList);
    }

    /// <summary>The dialog runs a shell command, so spaces and quotes in the path must not split it.</summary>
    [Fact]
    public void MacOS_starts_the_helper_through_the_dialog_of_the_system()
    {
        var start = ElevatedHelper.StartInfo("osascript", "/Apps/Ann's tool", "/Apps/Ann's tool", ["--a", "b"], "/opt/net");

        Assert.Equal("osascript", start.FileName);
        Assert.Contains("do shell script (item 1 of argv) with administrator privileges", start.ArgumentList);
        Assert.Equal(@"'env' 'DOTNET_ROOT=/opt/net' '/Apps/Ann'\''s tool' '--a' 'b'", start.ArgumentList[^1]);
    }

    [Fact]
    public void Application_started_with_the_dotnet_command_keeps_its_dll()
    {
        var start = ElevatedHelper.StartInfo("sudo", "/usr/bin/dotnet", "/opt/tool.dll", HelperArguments, null);

        Assert.Equal(["/usr/bin/dotnet", "/opt/tool.dll", .. HelperArguments], start.ArgumentList);
    }

    /// <summary>The prompts clear the environment, and the application needs this to find its runtime.</summary>
    [Fact]
    public void Custom_runtime_location_is_passed_on()
    {
        var start = ElevatedHelper.StartInfo("sudo", "/opt/tool", "/opt/tool", [], "/home/me/.dotnet");

        Assert.Equal(["env", "DOTNET_ROOT=/home/me/.dotnet", "/opt/tool"], start.ArgumentList);
    }

    [Fact]
    public async Task Snapshot_sent_by_the_helper_is_received()
    {
        var pipe = ElevatedHelper.NewPipeName();
        var receive = ElevatedHelper.ReceiveAsync(OtherProgram, pipe, CancellationToken.None);
        // Larger than the buffer of the pipe, so it arrives in pieces.
        var name = new string('x', 1_000_000);

        await ElevatedHelper.SendAsync(new MachineSnapshot { MachineName = name }, pipe, CancellationToken.None);

        Assert.Equal(name, (await receive)?.MachineName);
    }

    [Fact]
    public async Task Declined_prompt_gives_no_snapshot() =>
        Assert.Null(await ElevatedHelper.ReceiveAsync(OtherProgram, ElevatedHelper.NewPipeName(), CancellationToken.None));

    [Fact]
    public async Task Missing_prompt_program_gives_no_snapshot() =>
        Assert.Null(await ElevatedHelper.ReceiveAsync(
            new ProcessStartInfo("no-such-program"), ElevatedHelper.NewPipeName(), CancellationToken.None));
}
