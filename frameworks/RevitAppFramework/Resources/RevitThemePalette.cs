/*
Adapted from Revit.Themes (https://github.com/kristoffer-tungland/Revit.Themes).

MIT License

Copyright (c) 2026 Kristoffer Tungland

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/
using DictionaryEntry = global::System.Collections.DictionaryEntry;
using Application = global::System.Windows.Application;
using ApplicationTheme = global::Wpf.Ui.Appearance.ApplicationTheme;
using Color = global::System.Windows.Media.Color;
using ResourceDictionary = global::System.Windows.ResourceDictionary;
using SolidColorBrush = global::System.Windows.Media.SolidColorBrush;

namespace RevitAppFramework.Resources;

internal sealed class RevitThemePalette
{
    // Snapshot of UIFramework themes/themecolorlight.xaml and themecolordark.xaml in Revit 2026.
    private static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, Color> LightSnapshot = ColorTable(
        ("HigStatusBarBkg", 0xFFF5F5F5), ("PushButtonFaceColor", 0xFFEEEEEE), ("AGridInteriorColor", 0xFFFFFFFF),
        ("AGridHeaderColor", 0xFFE6E6E6), ("PushButtonHoverColor", 0xFFDEDEDE), ("ComboBorderColor", 0xFFCCCCCC),
        ("AGridBorderColor", 0xFFECECEC), ("PushButtonTextColor", 0xFF3C3C3C), ("OKButtonFaceColor", 0xFF0696D7),
        ("OKButtonHoverColor", 0xFF1893CA), ("OKButtonPressedColor", 0xFF2490C1));

    private static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, Color> DarkSnapshot = ColorTable(
        ("HigStatusBarBkg", 0xFF3B4453), ("PushButtonFaceColor", 0xFF2E3440), ("AGridInteriorColor", 0xFF3B4453),
        ("AGridHeaderColor", 0xFF222933), ("PushButtonHoverColor", 0xFF434C5A), ("ComboBorderColor", 0xFF687689),
        ("AGridBorderColor", 0xFF485263), ("PushButtonTextColor", 0xFFF5F5F5), ("OKButtonFaceColor", 0xFF0696D7),
        ("OKButtonHoverColor", 0xFF21A0DB), ("OKButtonPressedColor", 0xFF33A5DC));

    private readonly global::System.Collections.Generic.IReadOnlyDictionary<string, Color> _colors;

    private RevitThemePalette(ApplicationTheme theme, global::System.Collections.Generic.IReadOnlyDictionary<string, Color> colors)
    {
        Theme = theme;
        _colors = colors;
    }

    public ApplicationTheme Theme { get; }
    /// <summary>A Revit color by name; the snapshot fills in names this Revit version does not define.</summary>
    private Color this[string revitName] =>
        _colors.TryGetValue(revitName, out var color) ? color : Snapshot(Theme)[revitName];

    /// <summary>Panels such as the Properties palette.</summary>
    public Color Background => this["HigStatusBarBkg"];
    public Color ControlBackground => this["PushButtonFaceColor"];
    public Color InputBackground => this["AGridInteriorColor"];
    public Color HeaderBackground => this["AGridHeaderColor"];
    public Color Hover => this["PushButtonHoverColor"];
    public Color Border => this["ComboBorderColor"];
    public Color SubtleBorder => this["AGridBorderColor"];
    public Color Foreground => this["PushButtonTextColor"];
    /// <summary>Revit's accent: the face of OK buttons.</summary>
    public Color Accent => this["OKButtonFaceColor"];
    public Color AccentHover => this["OKButtonHoverColor"];
    public Color AccentPressed => this["OKButtonPressedColor"];

    // Called on Revit's UI thread before starting the extension window.
    public static RevitThemePalette Capture()
    {
        var themeManager = typeof(global::Autodesk.Revit.UI.UIApplication).Assembly.GetType("Autodesk.Revit.UI.UIThemeManager");
        var currentTheme = themeManager?.GetProperty("CurrentTheme")?.GetValue(null);
        var theme = global::System.String.Equals(currentTheme?.ToString(), "Dark", global::System.StringComparison.Ordinal)
            ? ApplicationTheme.Dark
            : ApplicationTheme.Light;
        return new RevitThemePalette(theme, ReadRevitColors(theme) ?? Snapshot(theme));
    }

    private static global::System.Collections.Generic.IReadOnlyDictionary<string, Color>? ReadRevitColors(ApplicationTheme theme)
    {
        var name = theme == ApplicationTheme.Dark ? "themecolordark" : "themecolorlight";
        try
        {
            var source = new global::System.Uri($"/UIFramework;component/themes/{name}.xaml", global::System.UriKind.Relative);
            if (Application.LoadComponent(source) is not ResourceDictionary dictionary)
                return null;

            var colors = new global::System.Collections.Generic.Dictionary<string, Color>(global::System.StringComparer.Ordinal);
            foreach (DictionaryEntry entry in dictionary)
            {
                if (entry.Key is string key)
                {
                    if (entry.Value is Color color)
                        colors[key] = color;
                    else if (entry.Value is SolidColorBrush brush)
                        colors[key] = brush.Color;
                }
            }

            return colors;
        }
        catch (global::System.IO.IOException)
        {
            return null;
        }
        catch (global::System.Windows.Markup.XamlParseException)
        {
            return null;
        }
    }

    private static global::System.Collections.Generic.IReadOnlyDictionary<string, Color> Snapshot(ApplicationTheme theme) =>
        theme == ApplicationTheme.Dark ? DarkSnapshot : LightSnapshot;

    private static global::System.Collections.Generic.IReadOnlyDictionary<string, Color> ColorTable(params (string Name, uint Argb)[] entries)
    {
        var colors = new global::System.Collections.Generic.Dictionary<string, Color>(global::System.StringComparer.Ordinal);
        foreach (var (name, argb) in entries)
            colors.Add(name, Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb));

        return colors;
    }
}
