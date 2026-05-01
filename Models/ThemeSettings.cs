public class ThemeSettings
{
    public string ThemeColor { get; set; } = "Orange";

    public event Action? OnChange;

    public void SetThemeColor(string color)
    {
        if (string.Equals(ThemeColor, color, StringComparison.Ordinal))
            return;

        ThemeColor = color;
        OnChange?.Invoke();
    }
}