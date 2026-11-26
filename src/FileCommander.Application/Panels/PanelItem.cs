using FileCommander.Domain.Entities;

namespace FileCommander.Application.Panels;

public sealed record PanelItem(
    string Name,
    string FullPath,
    bool IsDirectory,
    bool IsSymbolicLink,
    bool IsParentLink)
{
    public static PanelItem ParentLink(string parentPath) =>
        new("..", parentPath, IsDirectory: true, IsSymbolicLink: false, IsParentLink: true);

    public static PanelItem FromEntry(FileSystemEntry entry) =>
        new(entry.Name, entry.FullPath, entry.IsDirectory, entry.IsSymbolicLink, IsParentLink: false);
}
