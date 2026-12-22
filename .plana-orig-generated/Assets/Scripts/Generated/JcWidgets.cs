using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a key on the hub and a key
/// in a case are the same object with the same height, the same gold rule and the same
/// press feedback.
///
/// Every key registers itself with PointerRouter as it is built. Registration is not
/// something a view can forget: a key that was never registered would look perfect in a
/// screenshot and do nothing at all.
///
/// Captions are LIGHT everywhere. One font material means one shared outline, and here it
/// is near-black ink - so the primary call to action is a royal violet plate with a paper
/// caption, and the gold accent is spent on rules, rims, markers and VALUE text rather than
/// on button labels.
/// </summary>
public static class JcWidgets
{
    /// <summary>The smallest any control is allowed to be. A fingertip is about this wide
    /// on a 1080 x 2400 phone, where one canvas unit is one pixel.</summary>
    public static float TouchFloor { get; } = 128f;

    /// <summary>The primary call to action: royal violet with a gold rim and a paper
    /// caption, 12:1 against its own plate.</summary>
    public static JcKey Primary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        JcArt art = JcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        JcUi.Plate(rect, plate, JcPalette.WithAlpha(JcPalette.Gold, 0.85f), 30f);
        RectTransform body = JcUi.Stretch(rect, "Body", 4f, 4f, 4f, 4f);
        Image fill = JcUi.Plate(body, plate, JcPalette.Violet, 26f);
        JcUi.TopRule(body, JcPalette.WithAlpha(JcPalette.Lilac, 0.55f), 5f);
        TextMeshProUGUI caption = JcUi.Caption(rect, art == null ? null : art.Font, text, textSize, JcPalette.Paper, 34f);
        Button button = JcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new JcKey().Init(rect, button, fill, caption,
            JcPalette.Violet, JcPalette.Paper, JcPalette.Alt, JcPalette.Muted);
    }

    /// <summary>A secondary key: an inked plate with a violet rim.</summary>
    public static JcKey Secondary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        JcArt art = JcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        JcUi.Plate(rect, plate, JcPalette.Border, 26f);
        RectTransform body = JcUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = JcUi.Plate(body, plate, JcPalette.Alt, 22f);
        JcUi.TopRule(body, JcPalette.WithAlpha(JcPalette.Lilac, 0.3f), 3f);
        TextMeshProUGUI caption = JcUi.Caption(rect, art == null ? null : art.Font, text, textSize, JcPalette.Lilac, 24f);
        Button button = JcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new JcKey().Init(rect, button, fill, caption,
            JcPalette.Alt, JcPalette.Lilac, JcPalette.Surface, JcPalette.Muted);
    }

    /// <summary>An icon-only key: the two slots in the top bar. It carries no caption at
    /// all rather than a glyph character, because half of those render as a box on
    /// Android.</summary>
    public static JcKey IconKey(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
        JcArt art = JcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        JcUi.Plate(rect, plate, JcPalette.Border, 28f);
        RectTransform body = JcUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = JcUi.Plate(body, plate, JcPalette.Alt, 24f);
        RectTransform glyph = JcUi.Stretch(rect, "Glyph", 30f, 30f, 30f, 30f);
        JcUi.Picture(glyph, icon, JcPalette.Lilac);
        Button button = JcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new JcKey().Init(rect, button, fill, null,
            JcPalette.Alt, JcPalette.Lilac, JcPalette.Surface, JcPalette.Muted);
    }

    /// <summary>A raised card with a violet rim and a gold rule along its top edge. Returns
    /// the BODY, so nothing a caller adds can be laid over the rim and clipped by it.</summary>
    public static RectTransform Card(RectTransform rect, float cornerRadius)
    {
        JcArt art = JcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        RectTransform body = JcUi.Surface(rect, plate, JcPalette.Raised, cornerRadius, JcPalette.Border, 3f);
        JcUi.TopRule(body, JcPalette.WithAlpha(JcPalette.Gold, 0.75f), 4f);
        return body;
    }

    /// <summary>A recessed well: a bar track, the evidence tray bed, the cork under a
    /// corkboard.</summary>
    public static RectTransform Well(RectTransform rect, float cornerRadius)
    {
        JcArt art = JcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        return JcUi.Surface(rect, plate, JcPalette.Surface, cornerRadius, JcPalette.WithAlpha(JcPalette.Border, 0.8f), 3f);
    }

    /// <summary>A sheet pinned to the bottom of a screen: the hub footer, the control deck
    /// of a case.</summary>
    public static RectTransform Sheet(RectTransform parent, string label, float height)
    {
        RectTransform rt = JcUi.BottomSheet(parent, label, height);
        JcArt art = JcArt.Instance;
        JcUi.Plate(rt, art == null ? null : art.Plate, JcPalette.WithAlpha(JcPalette.Deep, 0.94f), 48f);
        JcUi.TopRule(rt, JcPalette.WithAlpha(JcPalette.Gold, 0.65f), 5f);
        return rt;
    }

    /// <summary>A labelled number: the value is the big element and the label the small one,
    /// so the thing worth reading is the thing that reads first. The host's size is passed
    /// in rather than measured, because this is built before any layout pass has run - and
    /// both rows are POINT anchored, which is the only shape a runtime TMP keeps (C.25c).</summary>
    public static TextMeshProUGUI Readout(RectTransform host, float width, float height,
                                          string label, string value, Color valueColour)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        float inner = width - 24f;
        RectTransform valueRect = JcUi.At(host, "Value", width * 0.5f, height * 0.33f, inner, height * 0.46f);
        TextMeshProUGUI valueLabel = JcUi.Label(valueRect, font, value, JcConfig.ValueSize, valueColour);

        RectTransform labelRect = JcUi.At(host, "Label", width * 0.5f, height * 0.74f, inner, height * 0.3f);
        JcUi.Label(labelRect, font, label, JcConfig.LabelSize, JcPalette.Muted);
        return valueLabel;
    }

    /// <summary>One stat pill: an accent dot, a big coloured value and a small caption. A
    /// pill with a zero value is never built - a row of empty pills reads as a broken
    /// screen, which is the whole reason the caller counts them first.</summary>
    public static void StatPill(RectTransform rect, float width, float height, string label, string value, Color accent)
    {
        RectTransform body = Card(rect, 26f);
        float bodyWidth = width - 6f;
        float bodyHeight = height - 6f;
        JcArt art = JcArt.Instance;

        RectTransform dot = JcUi.At(body, "Dot", bodyWidth * 0.5f, 22f, 14f, 14f);
        JcUi.Plate(dot, art == null ? null : art.Plate, accent, 7f);

        RectTransform valueRect = JcUi.At(body, "Value", bodyWidth * 0.5f, bodyHeight * 0.44f,
            bodyWidth - 20f, bodyHeight * 0.38f);
        JcUi.Label(valueRect, art == null ? null : art.Font, value, JcConfig.ValueSize, accent);

        RectTransform labelRect = JcUi.At(body, "Label", bodyWidth * 0.5f, bodyHeight * 0.8f,
            bodyWidth - 20f, bodyHeight * 0.26f);
        JcUi.Label(labelRect, art == null ? null : art.Font, label, JcConfig.LabelSize, JcPalette.Muted);
    }

    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void EmptyNote(RectTransform host, string message)
    {
        JcArt art = JcArt.Instance;
        RectTransform rt = JcUi.Stretch(host, "Empty", 40f, 30f, 40f, 30f);
        JcUi.Label(rt, art == null ? null : art.Font, message, JcConfig.BodySize, JcPalette.Muted);
    }

    /// <summary>The heading every secondary screen opens with, over a short gold rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
        JcArt art = JcArt.Instance;
        RectTransform rt = JcUi.At(parent, "Heading", JcConfig.CanvasHalf, centreY, 660f, 96f);
        JcUi.Label(rt, art == null ? null : art.Font, text, JcConfig.TitleSize, JcPalette.Paper);
        RectTransform rule = JcUi.At(parent, "HeadingRule", JcConfig.CanvasHalf, centreY + 64f, 420f, 4f);
        JcUi.Fill(rule, JcPalette.WithAlpha(JcPalette.Gold, 0.85f));
    }

    /// <summary>The BACK slot of a secondary page, in the same place on every one of them,
    /// so leaving a screen never has to be looked for.</summary>
    public static JcKey PageBack(RectTransform parent, System.Action handler)
    {
        JcArt art = JcArt.Instance;
        RectTransform rect = JcUi.At(parent, "BackKey", JcConfig.PageBackKeyX, JcConfig.HeadingY,
            JcConfig.IconKeySize, JcConfig.IconKeySize);
        return IconKey(rect, art == null ? null : art.IconBack, 0, handler);
    }

    /// <summary>
    /// The shell every secondary screen opens with: the study behind a heavy wash, the
    /// heading over its gold rule, and the BACK slot in the same corner on every one of
    /// them. The wash is far darker than the hub's, so no two of these screens can be
    /// mistaken for the hub by a frame comparison.
    /// </summary>
    public static RectTransform PageShell(RectTransform root, string heading, System.Action onBack)
    {
        JcArt art = JcArt.Instance;
        RectTransform back = JcUi.Stretch(root, "PageBackdrop", 0f, 0f, 0f, 0f);
        JcUi.Backdrop(back, art == null ? null : art.BgMain, Color.white);
        RectTransform wash = JcUi.Stretch(root, "PageWash", 0f, 0f, 0f, 0f);
        JcUi.Fill(wash, JcPalette.WithAlpha(JcPalette.Deep, 0.86f));
        RectTransform frame = JcUi.Frame(root);
        Heading(frame, heading, JcConfig.HeadingY);
        PageBack(frame, onBack);
        return frame;
    }

    /// <summary>The way out, in the same place at the bottom of every page.</summary>
    public static JcKey Footer(RectTransform frame, string text, System.Action handler)
    {
        RectTransform seat = JcUi.At(frame, "FooterKey", JcConfig.CanvasHalf, JcConfig.FooterKeyY,
            JcConfig.WideKeyWidth, JcConfig.KeyHeight);
        return Secondary(seat, text, JcConfig.CtaSize, 0, handler);
    }

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// An evidence card with its plate and its tag on it needs this: a catcher added on top
    /// would be a later sibling and would cover the very thing the card is for.
    ///
    /// No graphic is added at all. Input here is hit-tested against the rect by
    /// PointerRouter rather than raycast by the EventSystem, so a control does not need
    /// something drawn in it to be reachable - and press feedback lands on the whole card,
    /// which is what the player is actually touching.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
        Button button = JcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return button;
    }

    /// <summary>A rect that answers a tap AND accepts a drag landing on another such rect:
    /// the pins of the corkboard and the discard bin.</summary>
    public static Button DragArea(RectTransform rect, int layer, System.Action handler, System.Action<RectTransform> onDrop)
    {
        Button button = JcUi.Press(rect);
        Bind(button, handler);
        ListenDrag(rect, button, layer, onDrop);
        return button;
    }

    private static void Bind(Button button, System.Action handler)
    {
        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }

    private static void Listen(RectTransform rect, Button button, int layer)
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }

    private static void ListenDrag(RectTransform rect, Button button, int layer, System.Action<RectTransform> onDrop)
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.RegisterDrag(rect, button, layer, onDrop);
    }
}
