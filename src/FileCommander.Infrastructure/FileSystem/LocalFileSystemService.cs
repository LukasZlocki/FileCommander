using FileCommander.Application.Abstractions;
using FileCommander.Domain.Entities;

namespace FileCommander.Infrastructure.FileSystem;

public sealed class LocalFileSystemService : IFileSystemService
{
    public Task<IReadOnlyList<FileSystemEntry>> ListDirectoryAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var entries = new DirectoryInfo(path)
            .EnumerateFileSystemInfos()
            .Select(info => new FileSystemEntry(
                info.Name,
                info.FullName,
                info is DirectoryInfo,
                info is FileInfo file ? file.Length : 0,
                info.LastWriteTime,
                info.LinkTarget is not null,
                info.LinkTarget,
                info.UnixFileMode))
            .ToList();

        return Task.FromResult<IReadOnlyList<FileSystemEntry>>(entries);
    }
}
