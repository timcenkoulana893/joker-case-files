using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the case pause, the case closed, the case
/// gone cold, and the question a dossier reset asks before it erases anything.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its
/// keys one layer above everything under it, and PointerRouter only ever picks from the
/// highest live layer, so the screen beneath becomes unreachable the moment the card opens
/// and reachable again the moment it closes. There is no state for a path to forget to
/// clear.
///
/// The scrim is a graphic like any other and does NOT block anything by itself - it is
/// there so the card reads as being in front, which a screenshot has to show.
///
/// Every row position comes out of ONE arithmetic, exposed as statics, so the layout mirror
/// and the capture scenario read the row they tap out of the code that draws it instead of
/// out of a second copy of the same numbers.
/// </summary>
public sealed class JcModal
{
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int Layer { get; } = 10;

    public static float CardWidth { get; } = 900f;

    private static float Rim { get; } = 3f;

    private static float Pad { get; } = 44f;

    private static float Gap { get; } = 22f;

    private static float HeaderHeight { get; } = 108f;

    private static float BodyHeight { get; } = 110f;

    private static float ExtraHeight { get; } = 86f;

    private static float KeyHeight { get; } = 136f;

    /// <summary>The three fixed rows every card carries before its keys.</summary>
    public static int TextRows { get; } = 3;

    private RectTransform _root;

    public bool Open
    {
        get { return this._root != null && this._root.gameObject.activeSelf; }
    }

    /// <summary>Build the card, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public JcModal Init(RectTransform host)
    {
        this._root = JcUi.Stretch(host, "Modal", 0f, 0f, 0f, 0f);
        JcUi.Fill(this._root, JcPalette.WithAlpha(JcPalette.Deep, 0.78f));
        this._root.gameObject.SetActive(false);
        return this;
    }

    public void Hide()
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        this._root.gameObject.SetActive(false);
    }

    /// <summary>The height of each row of a card with this many keys, in order.</summary>
    public static float RowHeight(int index)
    {
        if (index == 0)
        {
            return HeaderHeight;
        }

        if (index == 1)
        {
            return BodyHeight;
        }

        if (index == 2)
        {
            return ExtraHeight;
        }

        return KeyHeight;
    }

    /// <summary>The height a card with this many keys comes out at.</summary>
    public static float CardHeightFor(int keys)
    {
        int rows = TextRows + keys;
        float total = Pad * 2f + Gap * (rows - 1);
        for (int i = 0; i < rows; i++)
        {
            total = total + RowHeight(i);
        }

        return total;
    }

    /// <summary>The centre of one card row, measured down from the top of the card BODY.
    /// Rows are centred on the body half width, not on the card half width less a padding,
    /// which is how a card ends up drawing every row a padding to the left of centre.</summary>
    public static float RowCanvasY(int index)
    {
        float y = Pad;
        for (int i = 0; i < index; i++)
        {
            y = y + RowHeight(i) + Gap;
        }

        return y + RowHeight(index) * 0.5f;
    }

    /// <summary>Where the card's row <paramref name="index"/> sits on the SCREEN, measured
    /// down from the top of the canvas. The card is centred in the panel, so this is the
    /// one number a capture scenario needs.</summary>
    public static float ScreenYOf(int keys, int index)
    {
        float cardTop = JcConfig.CanvasHeight * 0.5f - CardHeightFor(keys) * 0.5f;
        return cardTop + Rim + RowCanvasY(index);
    }

    public static float BodyWidth
    {
        get { return CardWidth - Rim * 2f; }
    }

    /// <summary>
    /// Raise a card with a header, a body line, one extra line and up to three keys. The
    /// card is rebuilt each time rather than reused: a pause and a closed case are
    /// different cards, and a reused one is how a pause ends up wearing the caption of a
    /// win.
    /// </summary>
    public void Show(string header, string body, string extra, Color headerTint,
                     string[] keys, System.Action<int> onKey)
    {
        if (this._root == null || keys == null)
        {
            return;
        }

        this.ClearKeys();
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform card = JcUi.Local(this._root, "Card", 0f, 0f, CardWidth, CardHeightFor(keys.Length));
        RectTransform cardBody = JcWidgets.Card(card, 38f);

        float centre = BodyWidth * 0.5f;
        float width = BodyWidth - Pad;

        RectTransform headerRect = JcUi.At(cardBody, "Header", centre, RowCanvasY(0), width, HeaderHeight);
        JcUi.Label(headerRect, font, header, JcConfig.TitleSize, headerTint);

        RectTransform bodyRect = JcUi.At(cardBody, "Body", centre, RowCanvasY(1), width, BodyHeight);
        JcUi.Label(bodyRect, font, body, JcConfig.CaptionSize, JcPalette.Paper);

        RectTransform extraRect = JcUi.At(cardBody, "Extra", centre, RowCanvasY(2), width, ExtraHeight);
        JcUi.Label(extraRect, font, extra, JcConfig.BodySize, JcPalette.Muted);

        this.BuildKeys(cardBody, centre, keys, onKey);

        this._root.gameObject.SetActive(true);
        this._root.SetAsLastSibling();
    }

    private void BuildKeys(RectTransform cardBody, float centre, string[] keys, System.Action<int> onKey)
    {
        float width = BodyWidth - Pad * 1.4f;
        for (int i = 0; i < keys.Length; i++)
        {
            int captured = i;
            RectTransform seat = JcUi.At(cardBody, "Key" + i.ToString(), centre,
                RowCanvasY(TextRows + i), width, KeyHeight);
            if (i == 0)
            {
                JcWidgets.Primary(seat, keys[i], JcConfig.CtaSize, Layer, () => onKey(captured));
                continue;
            }

            JcWidgets.Secondary(seat, keys[i], JcConfig.CtaSize, Layer, () => onKey(captured));
        }
    }

    private void ClearKeys()
    {
        if (this._root == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._root);
        }

        JcUi.Clear(this._root);
    }
}
