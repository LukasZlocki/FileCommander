using FileCommander.Application.Panels;
using FileCommander.Tests.Application;
using FileCommander.UI.Input;
using FileCommander.UI.Rendering;

namespace FileCommander.Tests.UI;

public sealed class ScreenLayoutTests
{
    [Fact]
    public void Compute_SplitsWidthBetweenPanelsAndReservesFooter()
    {
        var layout = ScreenLayout.Compute(80, 24);

        Assert.Equal(new Rect(0, 0, 40, 23), layout.Left);
        Assert.Equal(new Rect(40, 0, 40, 23), layout.Right);
        Assert.Equal(new Rect(0, 23, 80, 1), layout.Footer);
    }

    [Fact]
    public void Compute_OddWidthGivesExtraColumnToRightPanel()
    {
        var layout = ScreenLayout.Compute(81, 10);

        Assert.Equal(40, layout.Left.Width);
        Assert.Equal(41, layout.Right.Width);
        Assert.Equal(layout.Left.Right, layout.Right.X);
    }

    [Theory]
    [InlineData(39, 10, false)]
    [InlineData(40, 5, false)]
    [InlineData(40, 6, true)]
    public void IsUsable_RequiresMinimumSize(int width, int height, bool expected)
    {
        Assert.Equal(expected, ScreenLayout.IsUsable(width, height));
    }
}

public sealed class KeyMapperTests
{
    private static ConsoleKeyInfo Key(ConsoleKey key, char ch = '\0', bool control = false) =>
        new(ch, key, false, false, control);

    [Theory]
    [InlineData(ConsoleKey.UpArrow, KeyCommand.MoveUp)]
    [InlineData(ConsoleKey.DownArrow, KeyCommand.MoveDown)]
    [InlineData(ConsoleKey.LeftArrow, KeyCommand.MoveLeft)]
    [InlineData(ConsoleKey.RightArrow, KeyCommand.MoveRight)]
    [InlineData(ConsoleKey.PageUp, KeyCommand.PageUp)]
    [InlineData(ConsoleKey.PageDown, KeyCommand.PageDown)]
    [InlineData(ConsoleKey.Home, KeyCommand.Home)]
    [InlineData(ConsoleKey.End, KeyCommand.End)]
    [InlineData(ConsoleKey.Enter, KeyCommand.Open)]
    [InlineData(ConsoleKey.Backspace, KeyCommand.GoUp)]
    [InlineData(ConsoleKey.Tab, KeyCommand.SwitchPanel)]
    [InlineData(ConsoleKey.Escape, KeyCommand.Quit)]
    public void Map_NavigationKeys(ConsoleKey key, KeyCommand expected)
    {
        Assert.Equal(expected, KeyMapper.Map(Key(key)));
    }

    [Fact]
    public void Map_CtrlC_Quits()
    {
        Assert.Equal(KeyCommand.Quit, KeyMapper.Map(Key(ConsoleKey.C, '\x03', control: true)));
    }

    [Fact]
    public void Map_UnboundLetter_ReturnsNone()
    {
        Assert.Equal(KeyCommand.None, KeyMapper.Map(Key(ConsoleKey.Q, 'q')));
    }
}

public sealed class PanelRendererTests
{
    [Fact]
    public void GetViewport_DerivesRowsAndColumnsFromInnerArea()
    {
        var viewport = PanelRenderer.GetViewport(new Rect(0, 0, 40, 23));

        Assert.Equal(21, viewport.Rows);
        Assert.Equal(2, viewport.VisibleColumns);
        Assert.Equal(19, viewport.ColumnWidth);
    }

    [Fact]
    public void GetViewport_NarrowPanelStillShowsOneColumn()
    {
        var viewport = PanelRenderer.GetViewport(new Rect(0, 0, 10, 5));

        Assert.Equal(1, viewport.VisibleColumns);
        Assert.Equal(3, viewport.Rows);
    }

    [Fact]
    public async Task Render_DrawsBorderAndHighlightsCursorOnActivePanel()
    {
        var fileSystem = new FakeFileSystemService()
            .WithDirectory("/work", FakeFileSystemService.File("/work", "notes.txt"));
        var panel = new PanelState(fileSystem);
        await panel.LoadAsync("/work");
        panel.SetViewport(4, 1);
        panel.MoveDown();

        var buffer = new ScreenBuffer(20, 6);
        PanelRenderer.Render(buffer, new Rect(0, 0, 20, 6), panel, isActive: true);

        Assert.Equal('┌', buffer.Get(0, 0).Character);
        Assert.Equal('┘', buffer.Get(19, 5).Character);
        Assert.Equal(Palette.ActiveCursorBackground, buffer.Get(1, 2).Background);
    }
}
