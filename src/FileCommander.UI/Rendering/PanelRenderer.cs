using FileCommander.Application.Panels;

namespace FileCommander.UI.Rendering;

public readonly record struct PanelViewport(int Rows, int VisibleColumns, int ColumnWidth);

public static class PanelRenderer
{
    public const int MinColumnWidth = 18;

    public static PanelViewport GetViewport(Rect area)
    {
        var innerWidth = Math.Max(0, area.Width - 2);
        var innerHeight = Math.Max(1, area.Height - 2);
        var visibleColumns = Math.Max(1, innerWidth / MinColumnWidth);
        return new PanelViewport(innerHeight, visibleColumns, innerWidth / visibleColumns);
    }

    public static void Render(ScreenBuffer buffer, Rect area, PanelState panel, bool isActive)
    {
        if (area.Width < 4 || area.Height < 3)
        {
            return;
        }

        var border = isActive ? Palette.ActiveBorder : Palette.InactiveBorder;
        buffer.Fill(area, ' ', Palette.Text, Palette.Background);
        DrawBorder(buffer, area, border);

        var titleWidth = area.Width - 4;
        buffer.Write(area.X + 2, area.Y, $" {FitPathEnd(panel.Location, titleWidth - 2)} ", titleWidth, border, Palette.Background);

        DrawItems(buffer, area, panel, GetViewport(area), isActive);

        if (panel.StatusMessage is not null)
        {
            buffer.Write(area.X + 2, area.Bottom - 1, $" {panel.StatusMessage} ", area.Width - 4, Palette.Status, Palette.Background);
        }
    }

    private static void DrawItems(ScreenBuffer buffer, Rect area, PanelState panel, PanelViewport viewport, bool isActive)
    {
        var textWidth = viewport.ColumnWidth - 1;

        for (var column = 0; column < viewport.VisibleColumns; column++)
        {
            for (var row = 0; row < viewport.Rows; row++)
            {
                var index = ((panel.ViewportLeftColumn + column) * viewport.Rows) + row;
                if (index >= panel.Items.Count)
                {
                    break;
                }

                var item = panel.Items[index];
                var x = area.X + 1 + (column * viewport.ColumnWidth);
                var y = area.Y + 1 + row;
                var isCursor = index == panel.CursorIndex;

                var foreground = item.IsDirectory ? Palette.Directory : Palette.Text;
                var background = Palette.Background;
                if (isCursor)
                {
                    (foreground, background) = isActive
                        ? (Palette.ActiveCursorText, Palette.ActiveCursorBackground)
                        : (Palette.InactiveCursorText, Palette.Background);
                    buffer.Fill(new Rect(x, y, viewport.ColumnWidth, 1), ' ', foreground, background);
                }

                var marker = isCursor && !isActive ? '>' : ' ';
                buffer.Write(x, y, $"{marker}{ItemLabel(item)}", textWidth, foreground, background);
            }
        }
    }

    private static string ItemLabel(PanelItem item)
    {
        if (item.IsParentLink)
        {
            return item.Name;
        }

        if (item.IsSymbolicLink)
        {
            return $"{item.Name}@";
        }

        return item.IsDirectory ? $"{item.Name}/" : item.Name;
    }

    private static void DrawBorder(ScreenBuffer buffer, Rect area, ConsoleColor color)
    {
        var right = area.Right - 1;
        var bottom = area.Bottom - 1;

        for (var x = area.X + 1; x < right; x++)
        {
            buffer.Set(x, area.Y, '─', color, Palette.Background);
            buffer.Set(x, bottom, '─', color, Palette.Background);
        }

        for (var y = area.Y + 1; y < bottom; y++)
        {
            buffer.Set(area.X, y, '│', color, Palette.Background);
            buffer.Set(right, y, '│', color, Palette.Background);
        }

        buffer.Set(area.X, area.Y, '┌', color, Palette.Background);
        buffer.Set(right, area.Y, '┐', color, Palette.Background);
        buffer.Set(area.X, bottom, '└', color, Palette.Background);
        buffer.Set(right, bottom, '┘', color, Palette.Background);
    }

    private static string FitPathEnd(string path, int maxWidth)
    {
        if (maxWidth <= 0 || path.Length <= maxWidth)
        {
            return path;
        }

        return string.Concat("…", path.AsSpan(path.Length - (maxWidth - 1)));
    }
}
