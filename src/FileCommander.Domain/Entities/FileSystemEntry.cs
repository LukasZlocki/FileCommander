namespace FileCommander.Domain.Entities;

public sealed record FileSystemEntry(
    string Name,
    string FullPath,
    bool IsDirectory,
    long SizeBytes,
    DateTime LastModified,
    bool IsSymbolicLink,
    string? LinkTarget,
    UnixFileMode Permissions)
{
    public bool IsHidden => Name.StartsWith('.');
}
