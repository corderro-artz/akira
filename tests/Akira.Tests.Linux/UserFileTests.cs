using System.Runtime.InteropServices;
using Vaporsoft.Akira.Shared;

namespace Vaporsoft.Akira.Tests.Linux;

/// <summary>
/// Any user can put a file in their home directory that never ends, and root reads it too.
/// The code is shared with macOS.
/// </summary>
public sealed class UserFileTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("akira").FullName;

    [Fact]
    public void Normal_file_is_read()
    {
        Assert.Equal("Exec=a"u8.ToArray(), Files.ReadUserFile(Create("a.desktop", "Exec=a"u8.ToArray())));
    }

    [Fact]
    public void Missing_empty_and_large_files_have_no_content()
    {
        Assert.Null(Files.ReadUserFile(Path.Combine(_directory, "missing")));
        Assert.Null(Files.ReadUserFile(Create("empty", [])));
        Assert.Null(Files.ReadUserFile(Create("large", new byte[Files.LargestUserFile + 1])));
        Assert.NotNull(Files.ReadUserFile(Create("largest", new byte[Files.LargestUserFile])));
    }

    /// <summary>Does nothing on Windows, which does not have these files.</summary>
    [Fact]
    public async Task Files_that_never_end_are_not_read()
    {
        if (OperatingSystem.IsWindows())
            return;

        var pipe = Path.Combine(_directory, "pipe");
        Assert.Equal(0, mkfifo(pipe, 0x180));
        var target = Create("target", "Exec=a"u8.ToArray());

        var read = Task.Run(() =>
        {
            Assert.Null(Files.ReadUserFile(pipe));
            Assert.Null(Files.ReadUserFile(Link("to-pipe", pipe)));
            Assert.Null(Files.ReadUserFile(Link("to-device", "/dev/zero")));
            Assert.Equal("Exec=a"u8.ToArray(), Files.ReadUserFile(Link("to-file", target)));
        });

        await read.WaitAsync(TimeSpan.FromSeconds(10));
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private string Create(string name, byte[] content)
    {
        var path = Path.Combine(_directory, name);
        File.WriteAllBytes(path, content);
        return path;
    }

    private string Link(string name, string target) =>
        File.CreateSymbolicLink(Path.Combine(_directory, name), target).FullName;

    [DllImport("libc", CharSet = CharSet.Ansi)]
    private static extern int mkfifo(string path, uint mode);
}
