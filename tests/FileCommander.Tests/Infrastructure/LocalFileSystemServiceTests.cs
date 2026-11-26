using FileCommander.Infrastructure.FileSystem;

namespace FileCommander.Tests.Infrastructure;

public sealed class LocalFileSystemServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "fc-tests-" + Guid.NewGuid().ToString("N"));

    public LocalFileSystemServiceTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "subdir"));
        File.WriteAllText(Path.Combine(_root, "file.txt"), "hello");
    }

    [Fact]
    public async Task ListDirectoryAsync_ReturnsDirectoriesAndFiles()
    {
        var service = new LocalFileSystemService();

        var entries = await service.ListDirectoryAsync(_root);

        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, e => e.Name == "subdir" && e.IsDirectory);
        Assert.Contains(entries, e => e.Name == "file.txt" && !e.IsDirectory && e.SizeBytes == 5);
    }

    [Fact]
    public async Task ListDirectoryAsync_DetectsSymbolicLinksAndTargets()
    {
        File.CreateSymbolicLink(Path.Combine(_root, "link.txt"), "file.txt");
        File.CreateSymbolicLink(Path.Combine(_root, "broken"), "missing-target");

        var entries = await new LocalFileSystemService().ListDirectoryAsync(_root);

        var link = entries.Single(e => e.Name == "link.txt");
        Assert.True(link.IsSymbolicLink);
        Assert.Equal("file.txt", link.LinkTarget);
        Assert.True(entries.Single(e => e.Name == "broken").IsSymbolicLink);
        Assert.False(entries.Single(e => e.Name == "file.txt").IsSymbolicLink);
    }

    [Fact]
    [System.Runtime.Versioning.SupportedOSPlatform("linux")]
    public async Task ListDirectoryAsync_ExposesPosixPermissionsAndHiddenFlag()
    {
        var path = Path.Combine(_root, ".secret");
        File.WriteAllText(path, "x");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);

        var entries = await new LocalFileSystemService().ListDirectoryAsync(_root);

        var entry = entries.Single(e => e.Name == ".secret");
        Assert.True(entry.IsHidden);
        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, entry.Permissions);
        Assert.False(entries.Single(e => e.Name == "file.txt").IsHidden);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
