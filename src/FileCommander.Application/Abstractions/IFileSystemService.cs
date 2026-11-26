using FileCommander.Domain.Entities;

namespace FileCommander.Application.Abstractions;

public interface IFileSystemService
{
    Task<IReadOnlyList<FileSystemEntry>> ListDirectoryAsync(string path, CancellationToken cancellationToken = default);
}
