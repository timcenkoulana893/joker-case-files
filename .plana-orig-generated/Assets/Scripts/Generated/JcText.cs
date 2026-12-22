using TMPro;
using UnityEngine;

/// <summary>
/// The one place every TMP label in this app is configured: word wrap OFF so the engine
/// never decides where a line ends, breaks placed by hand in the string, autosize ALWAYS
/// on, and the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that THROWS
/// rather than returning null. The outline lives in the shared font material, themed to
/// this palette, so no label needs an instance of its own.
/// </summary>
public static class JcText
{
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.enableAutoSizing = true;
        label.fontSizeMin = JcConfig.FontMin;
        label.fontSizeMax = Mathf.Max(JcConfig.FontMin, size);
        label.fontSize = Mathf.Max(JcConfig.FontMin, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void SetText(TextMeshProUGUI label, string value)
    {
        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void SetColour(TextMeshProUGUI label, Color colour)
    {
        if (label == null)
        {
            return;
        }

        label.color = colour;
    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
        return first + JcConfig.Br + second;
    }

    /// <summary>A count against a total, the way every screen says it.</summary>
    public static string OutOf(int value, int total)
    {
        return value.ToString() + " / " + total.ToString();
    }

    /// <summary>The case clock, as minutes and seconds. Built with + from plain literals,
    /// and the seconds are padded by hand so no format string is involved.</summary>
    public static string Clock(float seconds)
    {
        int whole = Mathf.Max(0, Mathf.CeilToInt(seconds));
        int minutes = whole / 60;
        int rest = whole % 60;
        if (rest < 10)
        {
            return minutes.ToString() + ":0" + rest.ToString();
        }

        return minutes.ToString() + ":" + rest.ToString();
    }

    /// <summary>A signed clock change, the way the HUD calls one out.</summary>
    public static string Delta(float seconds)
    {
        int whole = Mathf.RoundToInt(seconds);
        if (whole >= 0)
        {
            return "+" + whole.ToString() + "s";
        }

        return whole.ToString() + "s";
    }

    /// <summary>A multiplier, to two decimals, with no format string.</summary>
    public static string Multiplier(float value)
    {
        return "x" + value.ToString("0.00");
    }

    /// <summary>A labelled figure, so every caption of this kind is spelled one way.</summary>
    public static string Stat(string label, string value)
    {
        return label + "  " + value;
    }
}
