namespace FileCommander.UI.Rendering;

public readonly record struct ScreenLayout(Rect Left, Rect Right, Rect Footer)
{
    public const int MinWidth = 40;
    public const int MinHeight = 6;

    public static bool IsUsable(int width, int height) => width >= MinWidth && height >= MinHeight;

    public static ScreenLayout Compute(int width, int height)
    {
        const int footerHeight = 1;
        var panelsHeight = height - footerHeight;
        var leftWidth = width / 2;

        return new ScreenLayout(
            new Rect(0, 0, leftWidth, panelsHeight),
            new Rect(leftWidth, 0, width - leftWidth, panelsHeight),
            new Rect(0, height - footerHeight, width, footerHeight));
    }
}
