namespace FileCommander.UI.Input;

public static class KeyMapper
{
    public static KeyCommand Map(ConsoleKeyInfo key) => key.Key switch
    {
        ConsoleKey.UpArrow => KeyCommand.MoveUp,
        ConsoleKey.DownArrow => KeyCommand.MoveDown,
        ConsoleKey.LeftArrow => KeyCommand.MoveLeft,
        ConsoleKey.RightArrow => KeyCommand.MoveRight,
        ConsoleKey.PageUp => KeyCommand.PageUp,
        ConsoleKey.PageDown => KeyCommand.PageDown,
        ConsoleKey.Home => KeyCommand.Home,
        ConsoleKey.End => KeyCommand.End,
        ConsoleKey.Enter => KeyCommand.Open,
        ConsoleKey.Backspace => KeyCommand.GoUp,
        ConsoleKey.Tab => KeyCommand.SwitchPanel,
        ConsoleKey.Escape => KeyCommand.Quit,
        ConsoleKey.C when key.Modifiers.HasFlag(ConsoleModifiers.Control) => KeyCommand.Quit,
        _ => KeyCommand.None
    };
}
