using FileCommander.Application.Abstractions;
using FileCommander.Domain.Entities;

namespace FileCommander.Application.Panels;

public sealed class PanelState
{
    private readonly IFileSystemService _fileSystem;
    private List<PanelItem> _items = [];
    private int _rows = 1;
    private int _visibleColumns = 1;

    public PanelState(IFileSystemService fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public string Location { get; private set; } = string.Empty;

    public IReadOnlyList<PanelItem> Items => _items;

    public int CursorIndex { get; private set; }

    public int ViewportLeftColumn { get; private set; }

    public string? StatusMessage { get; private set; }

    public PanelItem? CurrentItem => _items.Count == 0 ? null : _items[CursorIndex];

    private int ColumnCount => (_items.Count + _rows - 1) / _rows;

    private int PageSize => _rows * _visibleColumns;

    public async Task LoadAsync(string path, string? selectName = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FileSystemEntry> entries;
        try
        {
            entries = await _fileSystem.ListDirectoryAsync(path, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            StatusMessage = $"Permission denied: {path}";
            return;
        }
        catch (IOException exception)
        {
            StatusMessage = $"Cannot read {path}: {exception.Message}";
            return;
        }

        var items = new List<PanelItem>();
        var parent = ParentOf(path);
        if (parent is not null)
        {
            items.Add(PanelItem.ParentLink(parent));
        }

        items.AddRange(entries
            .OrderBy(entry => entry.IsDirectory ? 0 : 1)
            .ThenBy(entry => entry.Name, StringComparer.Ordinal)
            .Select(PanelItem.FromEntry));

        _items = items;
        Location = path;
        StatusMessage = null;
        CursorIndex = 0;
        ViewportLeftColumn = 0;

        if (selectName is not null)
        {
            var index = _items.FindIndex(item => item.Name == selectName);
            if (index >= 0)
            {
                CursorIndex = index;
            }
        }

        EnsureCursorVisible();
    }

    public void SetViewport(int rows, int visibleColumns)
    {
        _rows = Math.Max(1, rows);
        _visibleColumns = Math.Max(1, visibleColumns);
        EnsureCursorVisible();
    }

    public void MoveUp() => MoveCursorIfInRange(CursorIndex - 1);

    public void MoveDown() => MoveCursorIfInRange(CursorIndex + 1);

    public void MoveLeft() => MoveCursorIfInRange(CursorIndex - _rows);

    public void MoveRight() => MoveCursorIfInRange(CursorIndex + _rows);

    public void PageUp() => MoveCursorClamped(CursorIndex - PageSize);

    public void PageDown() => MoveCursorClamped(CursorIndex + PageSize);

    public void MoveToFirst() => MoveCursorClamped(0);

    public void MoveToLast() => MoveCursorClamped(_items.Count - 1);

    public async Task EnterSelectedAsync(CancellationToken cancellationToken = default)
    {
        var item = CurrentItem;
        if (item is null)
        {
            return;
        }

        if (item.IsParentLink)
        {
            await GoUpAsync(cancellationToken);
            return;
        }

        if (item.IsDirectory)
        {
            await LoadAsync(item.FullPath, cancellationToken: cancellationToken);
        }
    }

    public async Task GoUpAsync(CancellationToken cancellationToken = default)
    {
        var parent = ParentOf(Location);
        if (parent is null)
        {
            return;
        }

        await LoadAsync(parent, Path.GetFileName(Location), cancellationToken);
    }

    private void MoveCursorIfInRange(int index)
    {
        if (index >= 0 && index < _items.Count)
        {
            CursorIndex = index;
            EnsureCursorVisible();
        }
    }

    private void MoveCursorClamped(int index)
    {
        if (_items.Count == 0)
        {
            return;
        }

        CursorIndex = Math.Clamp(index, 0, _items.Count - 1);
        EnsureCursorVisible();
    }

    private void EnsureCursorVisible()
    {
        var column = CursorIndex / _rows;
        if (column < ViewportLeftColumn)
        {
            ViewportLeftColumn = column;
        }
        else if (column >= ViewportLeftColumn + _visibleColumns)
        {
            ViewportLeftColumn = column - _visibleColumns + 1;
        }

        ViewportLeftColumn = Math.Clamp(ViewportLeftColumn, 0, Math.Max(0, ColumnCount - _visibleColumns));
    }

    private static string? ParentOf(string path) =>
        Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(path));
}
