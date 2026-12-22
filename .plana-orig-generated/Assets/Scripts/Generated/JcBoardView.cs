using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The corkboard: every piece of evidence the room gave up, pinned around an ellipse, and
/// the yarn strung between the ones that follow each other.
///
/// Each card answers two gestures through ONE registration. Press and release on the same
/// card picks it up or puts it down; press on one card and release on another strings yarn
/// between them. That is why the hint band can honestly say DRAG PIN TO PIN while the
/// review capture, which can only tap, still reaches every action on the screen.
///
/// The yarn layer is created BEFORE the cards, so a line is drawn under the cards it joins
/// rather than across their faces (C.13).
/// </summary>
public sealed class JcBoardView
{
    private static float YarnThickness { get; } = 9f;

    private RectTransform _root;
    private RectTransform _yarnLayer;
    private RectTransform _cardLayer;
    private RectTransform _rubber;
    private Image _rubberFill;
    private JcRound _round;
    private JcCardView[] _cards;
    private Image[] _yarn;
    private System.Action<int> _onTouch;
    private System.Action<int, RectTransform> _onDrag;

    public RectTransform Root
    {
        get { return this._root; }
    }

    /// <summary>
    /// Build the board inside the playfield. The cork, then the yarn layer, then the cards:
    /// a line between two pins belongs under the pins it joins.
    /// </summary>
    public JcBoardView Build(RectTransform parent, JcRound round,
                             System.Action<int> onTouch, System.Action<int, RectTransform> onDrag)
    {
        JcArt art = JcArt.Instance;
        this._round = round;
        this._onTouch = onTouch;
        this._onDrag = onDrag;
        this._root = JcUi.Stretch(parent, "BoardLayer", 0f, 0f, 0f, 0f);

        RectTransform cork = JcUi.Stretch(this._root, "Cork", 0f, 0f, 0f, 0f);
        JcUi.Plate(cork, art == null ? null : art.Plate, JcPalette.Surface, 20f);

        // A faint grid of pin holes, so the cork is a surface rather than a flat rectangle.
        this.BuildCorkTexture();

        this._yarnLayer = JcUi.Stretch(this._root, "Yarn", 0f, 0f, 0f, 0f);
        this._rubber = JcUi.At(this._yarnLayer, "Rubber", 0f, 0f, 10f, YarnThickness);
        this._rubberFill = JcUi.Fill(this._rubber, JcPalette.WithAlpha(JcPalette.GoldSoft, 0.55f));
        this._rubber.gameObject.SetActive(false);

        this._cardLayer = JcUi.Stretch(this._root, "Cards", 0f, 0f, 0f, 0f);
        this.BuildYarn();
        this.BuildCards();
        this.Repaint();
        return this;
    }

    private void BuildCorkTexture()
    {
        JcArt art = JcArt.Instance;
        RectTransform holes = JcUi.Stretch(this._root, "CorkHoles", 0f, 0f, 0f, 0f);
        for (int row = 0; row < 6; row++)
        {
            for (int column = 0; column < 5; column++)
            {
                float x = (column + 0.5f) * JcConfig.InnerWidth / 5f;
                float y = (row + 0.5f) * JcConfig.InnerHeight / 6f;
                RectTransform dot = JcUi.At(holes, "Hole", x, y, 10f, 10f);
                JcUi.Plate(dot, art == null ? null : art.Plate, JcPalette.WithAlpha(JcPalette.Deep, 0.5f), 5f);
            }
        }
    }

    /// <summary>One yarn rect per chain link, all built hidden. A line is a plain fill
    /// rotated into place - its length and angle come from the two card centres, which is
    /// the only arithmetic a straight line between two points needs.</summary>
    private void BuildYarn()
    {
        this._yarn = new Image[JcCases.LinksPerCase];
        for (int i = 0; i < this._yarn.Length; i++)
        {
            RectTransform line = JcUi.At(this._yarnLayer, "Link" + i.ToString(), 0f, 0f, 10f, YarnThickness);
            this._yarn[i] = JcUi.Fill(line, JcPalette.Gold);
            line.gameObject.SetActive(false);
        }
    }

    private void BuildCards()
    {
        int count = this._round.MarkCount;
        this._cards = new JcCardView[count];
        for (int pin = 0; pin < count; pin++)
        {
            int mark = this._round.MarkAtPin(pin);
            Vector2 seat = PinCentre(pin, count);
            JcCardView card = new JcCardView().Build(this._cardLayer, mark,
                this._round.Layout.MarkTag[mark], this._round.Layout.MarkPlant[mark], seat.x, seat.y);
            this._cards[mark] = card;
            int captured = mark;
            JcWidgets.DragArea(card.Rect, 0, () => this.OnCardTap(captured), target => this.OnCardDrop(captured, target));
        }
    }

    /// <summary>Where pin <paramref name="pin"/> of <paramref name="count"/> sits: an even
    /// share of an ellipse, starting at the top. The two radii are chosen so neighbouring
    /// cards never overlap at either count the game uses, which the offline layout mirror
    /// checks rather than taking on trust.</summary>
    public static Vector2 PinCentre(int pin, int count)
    {
        float angle = 6.2831853f / Mathf.Max(1, count) * pin;
        float x = JcConfig.InnerWidth * 0.5f + JcConfig.BoardRadiusX * Mathf.Sin(angle);
        float y = JcConfig.InnerHeight * 0.5f - JcConfig.BoardRadiusY * Mathf.Cos(angle);
        return new Vector2(x, y);
    }

    private void OnCardTap(int mark)
    {
        if (this._onTouch == null)
        {
            return;
        }

        this._onTouch(mark);
    }

    /// <summary>A card was dragged somewhere. The target is another card, the discard, or
    /// nothing at all.</summary>
    private void OnCardDrop(int mark, RectTransform target)
    {
        if (this._onDrag == null || target == null)
        {
            return;
        }

        this._onDrag(mark, target);
    }

    /// <summary>Which card a rect belongs to, or -1 when it is the discard or anything
    /// else.</summary>
    public int MarkOfRect(RectTransform rect)
    {
        for (int i = 0; i < this._cards.Length; i++)
        {
            if (this._cards[i] != null && ReferenceEquals(this._cards[i].Rect, rect))
            {
                return i;
            }
        }

        return -1;
    }

    // -- painting -----------------------------------------------------------

    /// <summary>Redraw every state the board carries: which card is in hand, which are
    /// already in the chain, which have been discarded, and every length of yarn.</summary>
    public void Repaint()
    {
        for (int i = 0; i < this._cards.Length; i++)
        {
            JcCardView card = this._cards[i];
            if (card == null)
            {
                continue;
            }

            card.SetDiscarded(this._round.IsBinned(i));
            card.SetLinked(this.InChain(i));
            card.SetSelected(this._round.Selected == i);
        }

        this.PaintYarn();
    }

    /// <summary>A card counts as settled once either of the links it belongs to is strung,
    /// which is what makes progress through the chain visible without a second read-out.</summary>
    private bool InChain(int mark)
    {
        int place = this._round.Layout.ChainPlace(this._round.Layout.MarkTag[mark]);
        if (place < 0)
        {
            return false;
        }

        if (place > 0 && this._round.IsLinked(place - 1))
        {
            return true;
        }

        return place < JcCases.LinksPerCase && this._round.IsLinked(place);
    }

    private void PaintYarn()
    {
        for (int place = 0; place < this._yarn.Length; place++)
        {
            Image line = this._yarn[place];
            if (line == null)
            {
                continue;
            }

            bool strung = this._round.IsLinked(place);
            line.gameObject.SetActive(strung);
            if (!strung)
            {
                continue;
            }

            int from = this._round.MarkOfTag(this._round.Layout.Chain[place]);
            int to = this._round.MarkOfTag(this._round.Layout.Chain[place + 1]);
            if (from < 0 || to < 0)
            {
                continue;
            }

            this.StretchLine(line.rectTransform, this._cards[from].Centre, this._cards[to].Centre);
        }
    }

    /// <summary>Lay a plain rect between two points: its centre is their midpoint, its
    /// length their distance, its angle the one between them.</summary>
    private void StretchLine(RectTransform line, Vector2 from, Vector2 to)
    {
        Vector2 delta = to - from;
        line.anchoredPosition = from + delta * 0.5f;
        line.sizeDelta = new Vector2(delta.magnitude, YarnThickness);
        JcUi.SetAngle(line, Mathf.Atan2(delta.y, delta.x) * 57.29578f);
    }

    /// <summary>The line that follows the finger while a card is being dragged, so a drag
    /// looks like a drag rather than like nothing happening.</summary>
    public void TickRubber(PointerRouter router)
    {
        if (this._rubber == null)
        {
            return;
        }

        int source = this.DragSourceMark(router);
        if (source < 0)
        {
            this.HideRubber();
            return;
        }

        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this._yarnLayer,
            router.PointerPosition, router.CanvasCamera, out local);

        // ScreenPointToLocalPointInRectangle answers in PIVOT space, and every card sits in
        // ANCHOR space - the top-left corner of the same rect. Mixing the two silently puts
        // the loose end of the yarn half a board away from the finger.
        Vector2 anchored = new Vector2(local.x + JcConfig.InnerWidth * 0.5f,
                                       local.y - JcConfig.InnerHeight * 0.5f);
        this._rubber.gameObject.SetActive(true);
        this.StretchLine(this._rubber, this._cards[source].Centre, anchored);
    }

    private int DragSourceMark(PointerRouter router)
    {
        if (router == null || !router.Dragging)
        {
            return -1;
        }

        return this.MarkOfRect(router.DragSource);
    }

    public void HideRubber()
    {
        if (this._rubber == null || !this._rubber.gameObject.activeSelf)
        {
            return;
        }

        this._rubber.gameObject.SetActive(false);
    }

    public RectTransform CardRect(int mark)
    {
        if (this._cards == null || mark < 0 || mark >= this._cards.Length || this._cards[mark] == null)
        {
            return null;
        }

        return this._cards[mark].Rect;
    }

    public void SetVisible(bool visible)
    {
        if (this._root == null || this._root.gameObject.activeSelf == visible)
        {
            return;
        }

        this._root.gameObject.SetActive(visible);
    }
}
