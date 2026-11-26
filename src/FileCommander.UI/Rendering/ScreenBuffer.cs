using System.Text;

namespace FileCommander.UI.Rendering;

public readonly record struct Cell(char Character, ConsoleColor Foreground, ConsoleColor Background);

public sealed class ScreenBuffer
{
    private readonly Cell[] _cells;

    public ScreenBuffer(int width, int height)
    {
        Width = Math.Max(0, width);
        Height = Math.Max(0, height);
        _cells = new Cell[Width * Height];
        Fill(new Rect(0, 0, Width, Height), ' ', Palette.Text, Palette.Background);
    }

    public int Width { get; }

    public int Height { get; }

    public void Fill(Rect area, char character, ConsoleColor foreground, ConsoleColor background)
    {
        for (var y = area.Y; y < area.Bottom; y++)
        {
            for (var x = area.X; x < area.Right; x++)
            {
                Set(x, y, character, foreground, background);
            }
        }
    }

    public void Set(int x, int y, char character, ConsoleColor foreground, ConsoleColor background)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return;
        }

        _cells[(y * Width) + x] = new Cell(character, foreground, background);
    }

    public Cell Get(int x, int y) => _cells[(y * Width) + x];

    public void Write(int x, int y, string text, int maxWidth, ConsoleColor foreground, ConsoleColor background)
    {
        if (maxWidth <= 0)
        {
            return;
        }

        var visible = text.Length <= maxWidth
            ? text
            : string.Concat(text.AsSpan(0, maxWidth - 1), "…");

        for (var i = 0; i < visible.Length; i++)
        {
            Set(x + i, y, visible[i], foreground, background);
        }
    }

    public void Flush(TextWriter writer)
    {
        var output = new StringBuilder(Width * Height * 2);
        for (var y = 0; y < Height; y++)
        {
            output.Append($"\e[{y + 1};1H");
            ConsoleColor? currentForeground = null;
            ConsoleColor? currentBackground = null;

            for (var x = 0; x < Width; x++)
            {
                var cell = _cells[(y * Width) + x];
                if (cell.Foreground != currentForeground || cell.Background != currentBackground)
                {
                    output.Append($"\e[{SgrCode(cell.Foreground, background: false)};{SgrCode(cell.Background, background: true)}m");
                    currentForeground = cell.Foreground;
                    currentBackground = cell.Background;
                }

                output.Append(cell.Character);
            }
        }

        output.Append("\e[0m");
        writer.Write(output.ToString());
        writer.Flush();
    }

    private static int SgrCode(ConsoleColor color, bool background)
    {
        var index = (int)color;
        var baseCode = index < 8
            ? (background ? 40 : 30)
            : (background ? 100 : 90);
        return baseCode + (index % 8);
    }
}
