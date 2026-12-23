using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

public sealed class LinuxSystemTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();
    private readonly LinuxSystem _system = new();

    public void Dispose() => File.Delete(_path);

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(300_000)] // Larger than the buffer, such as /proc/cpuinfo of a big server.
    public void File_is_read_to_its_end(int length)
    {
        var content = Enumerable.Range(0, length).Select(i => (byte)('a' + (i % 26))).ToArray();
        File.WriteAllBytes(_path, content);

        Assert.Equal(content, _system.ReadBytes(_path));
        Assert.Equal(File.ReadAllText(_path), _system.ReadText(_path));
    }

    /// <summary>A snapshot reads hundreds of small files, so a new buffer for each would add up.</summary>
    [Fact]
    public void Reading_a_small_file_needs_little_memory()
    {
        File.WriteAllText(_path, "42\n");
        _system.ReadText(_path);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
            _system.ReadText(_path);

        Assert.InRange((GC.GetAllocatedBytesForCurrentThread() - before) / 100, 0, 2_000);
    }

    [Fact]
    public void Missing_file_is_null()
    {
        Assert.Null(_system.ReadText(_path + ".missing"));
        Assert.Null(_system.ReadBytes(_path + ".missing"));
    }

    [Fact]
    public async Task Provider_needs_no_arguments() =>
        Assert.NotNull((await new EnvironmentVariableSnapshotProvider().GetSnapshotAsync()).Source);
}
