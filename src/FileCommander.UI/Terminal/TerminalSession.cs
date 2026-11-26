namespace FileCommander.UI.Terminal;

public sealed class TerminalSession : IDisposable
{
    private const string EnterAlternateScreen = "\e[?1049h\e[?25l";
    private const string LeaveAlternateScreen = "\e[0m\e[?25h\e[?1049l";

    private readonly bool _originalTreatControlCAsInput;
    private readonly UnhandledExceptionEventHandler _restoreOnUnhandled;
    private int _restored;

    private TerminalSession()
    {
        _originalTreatControlCAsInput = Console.TreatControlCAsInput;
        _restoreOnUnhandled = (_, _) => Restore();

        Console.TreatControlCAsInput = true;
        Console.Write(EnterAlternateScreen);
        AppDomain.CurrentDomain.UnhandledException += _restoreOnUnhandled;
    }

    public static TerminalSession Start() => new();

    public void Dispose()
    {
        AppDomain.CurrentDomain.UnhandledException -= _restoreOnUnhandled;
        Restore();
    }

    private void Restore()
    {
        if (Interlocked.Exchange(ref _restored, 1) == 1)
        {
            return;
        }

        Console.TreatControlCAsInput = _originalTreatControlCAsInput;
        Console.Write(LeaveAlternateScreen);
        Console.Out.Flush();
    }
}
