using ResourceDictionary = global::System.Windows.ResourceDictionary;
using Color = global::System.Windows.Media.Color;
using Colors = global::System.Windows.Media.Colors;
using SolidColorBrush = global::System.Windows.Media.SolidColorBrush;
using ApplicationTheme = global::Wpf.Ui.Appearance.ApplicationTheme;

namespace RevitAppFramework.Resources;

internal static class RevitThemeResources
{
    public static void Apply(ResourceDictionary resources, RevitThemePalette palette)
    {
        var dark = palette.Theme == ApplicationTheme.Dark;

        var page = dark ? palette.ControlBackground : palette.Background;
        var card = dark ? palette.Background : palette.InputBackground;
        SetColorPair("ApplicationBackgroundColor", "ApplicationBackgroundBrush", page);
        SetColor("SolidBackgroundFillColorBase", page);
        SetColor("SolidBackgroundFillColorSecondary", palette.HeaderBackground);
        SetColor("SolidBackgroundFillColorTertiary", card);
        SetColor("SolidBackgroundFillColorQuarternary", dark ? palette.Hover : palette.InputBackground);
        SetColor("CardBackgroundFillColorDefault", card);
        SetColor("CardStrokeColorDefault", palette.SubtleBorder);
        SetColor("CardStrokeColorDefaultSolid", palette.SubtleBorder);
        SetColor("TextFillColorPrimary", palette.Foreground);
        SetColor("ControlFillColorInputActive", dark ? palette.HeaderBackground : palette.InputBackground);
        SetColor("ControlSolidFillColorDefault", dark ? palette.Hover : palette.InputBackground);
        SetColor("SystemFillColorSolidNeutralBackground", page);

        resources["WindowBackground"] = new SolidColorBrush(page);
        resources["ContentDialogBackground"] = new SolidColorBrush(palette.Background);
        resources["ContentDialogBorderBrush"] = new SolidColorBrush(palette.Border);
        foreach (var control in new[] { "Flyout", "ComboBoxDropDown", "ContextMenu", "ToolTip", "SnackBar" })
        {
            resources[control + "Background"] = new SolidColorBrush(card);
            resources[control + "BorderBrush"] = new SolidColorBrush(palette.Border);
        }

        SetColorPair("SystemAccentColor", "SystemAccentBrush", palette.Accent);
        SetColor("AccentFillColorDefault", palette.Accent);
        SetColor("AccentFillColorSecondary", palette.AccentHover);
        SetColor("AccentFillColorTertiary", palette.AccentPressed);
        SetAccentButtonColors("", palette.Accent);
        SetAccentButtonColors("PointerOver", palette.AccentHover);
        SetAccentButtonColors("Pressed", palette.AccentPressed);
        SetColor("TextOnAccentFillColorPrimary", ContrastingText(palette.Accent));

        void SetColor(string colorKey, Color color) => SetColorPair(colorKey, colorKey + "Brush", color);

        void SetColorPair(string colorKey, string brushKey, Color color)
        {
            resources[colorKey] = color;
            resources[brushKey] = new SolidColorBrush(color);
        }

        void SetAccentButtonColors(string state, Color color)
        {
            resources["AccentButtonBackground" + state] = new SolidColorBrush(color);
            resources["AccentButtonForeground" + state] = new SolidColorBrush(ContrastingText(color));
        }
    }

    private static Color ContrastingText(Color background)
    {
        var luminance = 0.2126 * background.ScR + 0.7152 * background.ScG + 0.0722 * background.ScB;
        // At this luminance, black and white have the same contrast ratio.
        return luminance >= 0.179 ? Colors.Black : Colors.White;
    }
}
