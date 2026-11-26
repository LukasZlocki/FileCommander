using FileCommander.Application.Panels;
using FileCommander.UI.Input;
using FileCommander.UI.Rendering;

namespace FileCommander.UI.App;

public sealed class FileCommanderApp
{
    private const string FooterHint = " ↑↓←→ Move  PgUp/PgDn Page  Home/End  Enter Open  Backspace Up  Tab Switch  Esc Quit ";
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(40);

    private readonly PanelState _left;
    private readonly PanelState _right;
    private PanelState _active;
    private (int Width, int Height) _frameSize;

    public FileCommanderApp(PanelState left, PanelState right)
    {
        _left = left;
        _right = right;
        _active = left;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        Render();

        while (!cancellationToken.IsCancellationRequested)
        {
            if (Console.KeyAvailable)
            {
                var command = KeyMapper.Map(Console.ReadKey(intercept: true));
                if (command == KeyCommand.Quit)
                {
                    return;
                }

                await ExecuteAsync(command, cancellationToken);
                Render();
            }
            else if ((Console.WindowWidth, Console.WindowHeight) != _frameSize)
            {
                Render();
            }
            else
            {
                await Task.Delay(PollInterval, cancellationToken);
            }
        }
    }

    private async Task ExecuteAsync(KeyCommand command, CancellationToken cancellationToken)
    {
        switch (command)
        {
            case KeyCommand.MoveUp:
                _active.MoveUp();
                break;
            case KeyCommand.MoveDown:
                _active.MoveDown();
                break;
            case KeyCommand.MoveLeft:
                _active.MoveLeft();
                break;
            case KeyCommand.MoveRight:
                _active.MoveRight();
                break;
            case KeyCommand.PageUp:
                _active.PageUp();
                break;
            case KeyCommand.PageDown:
                _active.PageDown();
                break;
            case KeyCommand.Home:
                _active.MoveToFirst();
                break;
            case KeyCommand.End:
                _active.MoveToLast();
                break;
            case KeyCommand.Open:
                await _active.EnterSelectedAsync(cancellationToken);
                break;
            case KeyCommand.GoUp:
                await _active.GoUpAsync(cancellationToken);
                break;
            case KeyCommand.SwitchPanel:
                _active = ReferenceEquals(_active, _left) ? _right : _left;
                break;
        }
    }

    private void Render()
    {
        var width = Console.WindowWidth;
        var height = Console.WindowHeight;
        _frameSize = (width, height);

        var buffer = new ScreenBuffer(width, height);
        if (!ScreenLayout.IsUsable(width, height))
        {
            buffer.Write(0, 0, "Terminal too small", width, Palette.Status, Palette.Background);
        }
        else
        {
            var layout = ScreenLayout.Compute(width, height);
            ApplyViewport(_left, layout.Left);
            ApplyViewport(_right, layout.Right);

            PanelRenderer.Render(buffer, layout.Left, _left, ReferenceEquals(_active, _left));
            PanelRenderer.Render(buffer, layout.Right, _right, ReferenceEquals(_active, _right));

            buffer.Fill(layout.Footer, ' ', Palette.FooterText, Palette.FooterBackground);
            buffer.Write(layout.Footer.X, layout.Footer.Y, FooterHint, layout.Footer.Width, Palette.FooterText, Palette.FooterBackground);
        }

        buffer.Flush(Console.Out);
    }

    private static void ApplyViewport(PanelState panel, Rect area)
    {
        var viewport = PanelRenderer.GetViewport(area);
        panel.SetViewport(viewport.Rows, viewport.VisibleColumns);
    }
}
