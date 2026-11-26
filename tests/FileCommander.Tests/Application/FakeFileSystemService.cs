using FileCommander.Application.Abstractions;
using FileCommander.Domain.Entities;

namespace FileCommander.Tests.Application;

internal sealed class FakeFileSystemService : IFileSystemService
{
    private readonly Dictionary<string, IReadOnlyList<FileSystemEntry>> _directories = new();
    private readonly Dictionary<string, Exception> _failures = new();

    public FakeFileSystemService WithDirectory(string path, params FileSystemEntry[] entries)
    {
        _directories[path] = entries;
        return this;
    }

    public FakeFileSystemService WithFailure(string path, Exception exception)
    {
        _failures[path] = exception;
        return this;
    }

    public Task<IReadOnlyList<FileSystemEntry>> ListDirectoryAsync(string path, CancellationToken cancellationToken = default)
    {
        if (_failures.TryGetValue(path, out var failure))
        {
            return Task.FromException<IReadOnlyList<FileSystemEntry>>(failure);
        }

        if (_directories.TryGetValue(path, out var entries))
        {
            return Task.FromResult(entries);
        }

        return Task.FromException<IReadOnlyList<FileSystemEntry>>(new DirectoryNotFoundException(path));
    }

    public static FileSystemEntry Dir(string parent, string name) =>
        new(name, Path.Combine(parent, name), true, 0, DateTime.UnixEpoch, false, null, UnixFileMode.None);

    public static FileSystemEntry File(string parent, string name) =>
        new(name, Path.Combine(parent, name), false, 1, DateTime.UnixEpoch, false, null, UnixFileMode.None);
}
