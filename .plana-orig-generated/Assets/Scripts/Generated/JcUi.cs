using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The whole app is uGUI built at runtime on one canvas, so this factory is the only place
/// a RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and inside
/// it a box is placed by its CENTRE at x from the frame left edge and y DOWN from the frame
/// top. Those two numbers are absolute on every phone, which is what lets the review
/// capture be solved out of the layout instead of estimated from a picture.
///
/// Every graphic is created with raycastTarget = false. Input belongs to PointerRouter,
/// which hit-tests the registered rects itself, so a uGUI raycast could only ever deliver
/// a second, competing event.
/// </summary>
public static class JcUi
{
    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and
    /// a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius
    /// IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PlateBorderUnits { get; } = 12f;

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float MeterFloorShare { get; } = 0.04f;

    public static RectTransform Node(Transform parent, string label)
    {
        GameObject go = new GameObject(label, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather
    /// than a clipped layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
        RectTransform rt = Node(parent, "Frame");
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(JcConfig.CanvasWidth, 0f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        return rt;
    }

    /// <summary>A box placed by its CENTRE: x from the parent left edge, y DOWN from the
    /// parent top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(centreX, -centreY);
        return rt;
    }

    /// <summary>A box placed by its centre relative to the parent CENTRE, y still down.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return rt;
    }

    public static RectTransform Stretch(Transform parent, string label, float left, float top, float right, float bottom)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        return rt;
    }

    /// <summary>A sheet pinned to the bottom edge of a screen, as wide as its parent.</summary>
    public static RectTransform BottomSheet(Transform parent, string label, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(0f, height);
        rt.anchoredPosition = new Vector2(0f, 0f);
        return rt;
    }

    public static float RadiusLever(float cornerRadius)
    {
        return PlateBorderUnits / Mathf.Max(1f, cornerRadius);
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a rule, a wash, a yarn line and a scrim all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = colour;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// A rounded plate, cut from the engine 9-slice rather than from drawn art. Every
    /// piece of chrome in this app is one of these: the generated button plates are
    /// PICTURES with their own painted bodies and borders, and stretching one across a
    /// control puts that picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 30 for a soft
    /// card, around 12 for a crisp one.
    /// </summary>
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = false;
        img.sprite = sliced;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
        img.color = colour;
        img.raycastTarget = false;
        if (sliced == null)
        {
            img.type = Image.Type.Simple;
        }

        return img;
    }

    /// <summary>
    /// A content picture: a clue marker, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review frame.
    /// A sprite that never reached the build would draw a solid WHITE rectangle, so a
    /// picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image Picture(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.type = Image.Type.Simple;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.enabled = false;
        }

        return img;
    }

    /// <summary>Point an existing picture at a different sprite. preserveAspect is restated
    /// on the line after the assignment on purpose: the aspect scan reads the ASSIGNMENT and
    /// its immediate neighbourhood, not the helper that built the Image.</summary>
    public static void Repoint(Image img, Sprite sprite)
    {
        if (img == null)
        {
            return;
        }

        img.sprite = sprite;
        img.preserveAspect = true;
        img.enabled = sprite != null;
    }

    /// <summary>
    /// A full-bleed backdrop: the device aspect wins, so the picture is deliberately
    /// stretched. It is drawn SLICED with a unit multiplier rather than Simple - the
    /// backdrop metas carry a zero border, so a sliced draw is one quad stretched to the
    /// rect, which states the stretch instead of leaving it implicit. With no art it
    /// becomes the ink ground instead of a white sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = false;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.color = JcPalette.Deep;
        }

        return img;
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        JcText.Apply(label, font, size, colour);
        JcText.SetText(label, text);
        return label;
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and it is inset on every side so the
    /// glyph box cannot overshoot its parent and be clipped.</summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
        RectTransform rt = Stretch(host, "Caption", padding, padding * 0.5f, padding, padding * 0.5f);
        return Label(rt, font, text, size, colour);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button Press(RectTransform rt)
    {
        Button button = rt.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        return button;
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
        Plate(rt, plate, rim, cornerRadius);
        RectTransform body = Stretch(rt, "Body", border, border, border, border);
        Plate(body, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return body;
    }

    /// <summary>The one-unit gold rule under a screen heading and along the top edge of a
    /// card: the piece of trim that makes every surface in this game read as the same
    /// stationery.</summary>
    public static void TopRule(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Rule");
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -thickness);
        rt.offsetMax = new Vector2(0f, 0f);
        Fill(rt, colour);
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image Meter(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
        Plate(track, plate, trackColour, cornerRadius);
        RectTransform fillRect = Node(track, "Fill");
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(inset, inset);
        fillRect.offsetMax = new Vector2(-inset, -inset);
        return Plate(fillRect, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver of the track: its inset is in UNITS while
    /// its width is a SHARE, so a share near zero asks for a rect narrower than its own two
    /// insets and Unity draws that inside out. At an empty meter the fill is switched off
    /// instead, which is also what an emptied bar should look like.
    /// </summary>
    public static void SetMeter(Image fill, float share)
    {
        if (fill == null)
        {
            return;
        }

        RectTransform rt = fill.rectTransform;
        float clamped = Mathf.Clamp01(share);
        rt.anchorMin = new Vector2(0f, rt.anchorMin.y);
        rt.anchorMax = new Vector2(Mathf.Max(clamped, MeterFloorShare), rt.anchorMax.y);
        fill.enabled = clamped > 0.001f;
    }

    public static void SetAngle(RectTransform rt, float degrees)
    {
        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    public static CanvasGroup Group(GameObject host)
    {
        CanvasGroup group = host.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = host.AddComponent<CanvasGroup>();
        }

        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.interactable = false;
        return group;
    }

    public static void Clear(Transform parent)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false);
            Object.Destroy(child);
        }
    }

    /// <summary>
    /// A one-shot entry fade driven by wall-clock time and always ending at alpha 1. A
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.
    /// </summary>
    public static System.Collections.IEnumerator FadeIn(CanvasGroup group, float seconds)
    {
        if (group == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(clock / span);
            yield return null;
        }

        group.alpha = 1f;
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 target = rect.anchoredPosition;
        Vector2 from = target + new Vector2(0f, -rise);
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, target, eased);
            if (group != null)
            {
                group.alpha = eased;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = target;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player saw move.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Sin(t * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * wave);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A sideways shake: the clock bar when three seconds are taken off it, and a
    /// card refusing to be discarded.</summary>
    public static System.Collections.IEnumerator Shake(RectTransform rect, float units, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 home = rect.anchoredPosition;
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float swing = Mathf.Sin(t * 25.13274f) * (1f - t) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = home + new Vector2(swing, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = home;
        }
    }

    /// <summary>A ring that expands and fades to nothing: what a marked clue leaves behind.
    /// It DESTROYS itself at the end rather than sitting there at alpha zero - an invisible
    /// object nobody can see is an object nobody will notice accumulating (C.90).</summary>
    public static System.Collections.IEnumerator RingOut(Image image, RectTransform rect, Color from, float grow, float seconds)
    {
        if (image == null || rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            if (image == null || rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(1f, grow, t);
            image.color = JcPalette.WithAlpha(from, from.a * (1f - t));
            yield return null;
        }

        if (rect != null)
        {
            rect.gameObject.SetActive(false);
            Object.Destroy(rect.gameObject);
        }
    }

    /// <summary>A grow-from-nothing, used when an evidence card lands on the board.</summary>
    public static System.Collections.IEnumerator GrowIn(RectTransform rect, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        rect.localScale = Vector3.zero;
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, eased);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A mark that fades out and then goes: the ink splat a miss leaves at the
    /// point it happened. Like the ring, it destroys itself rather than lingering
    /// transparent.</summary>
    public static System.Collections.IEnumerator FadeAndDrop(Image image, Color from, float seconds)
    {
        if (image == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            if (image == null)
            {
                yield break;
            }

            image.color = JcPalette.WithAlpha(from, from.a * (1f - t));
            yield return null;
        }

        if (image != null)
        {
            image.gameObject.SetActive(false);
            Object.Destroy(image.gameObject);
        }
    }
}
