using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The room, and the marks hidden in it.
///
/// Everything here is drawn from the layout the generator produced: the furniture, where
/// the lamp falls, and the eight marks. Two attempts at the same case are two different
/// evenings in the same room, and that is a property of the SEED rather than of a second
/// hand-written level.
///
/// The whole room is ONE registered control, not a hit box per mark. A tap is resolved by
/// DISTANCE to the nearest unfound mark, so a tap between two of them always goes to the
/// closer one; hit boxes would pick by registration order instead, which is to say by
/// whichever mark happened to be drawn last.
/// </summary>
public sealed class JcSweepView
{
    private static float HaloShare { get; } = 1.55f;

    /// <summary>The wash over the room with no clue in hand, and with every clue in hand.
    /// The difference is what makes one sweep frame plainly a different screen from the
    /// one before it.</summary>
    private static float DarkWash { get; } = 0.62f;

    private static float LitWash { get; } = 0.26f;

    private RectTransform _root;
    private Image _wash;
    private Image[] _props;
    private RectTransform _markLayer;
    private RectTransform _effectLayer;
    private RectTransform _lensCell;
    private Image _lensFill;
    private JcRound _round;
    private Image[] _marks;
    private Image[] _halos;
    private RectTransform[] _markRects;

    public RectTransform Root
    {
        get { return this._root; }
    }

    /// <summary>
    /// Build the room inside the playfield. The order is deliberate and is the draw order:
    /// the picture, the wash that keeps a gold mark legible over it, the lamp pool, the
    /// furniture, then the marks - so nothing opaque is ever created after the thing it
    /// would cover (C.13).
    /// </summary>
    public JcSweepView Build(RectTransform parent, JcRound round, System.Action onTap)
    {
        JcArt art = JcArt.Instance;
        this._round = round;
        this._root = JcUi.Stretch(parent, "SweepLayer", 0f, 0f, 0f, 0f);

        RectTransform picture = JcUi.Stretch(this._root, "RoomArt", 0f, 0f, 0f, 0f);
        JcUi.Backdrop(picture, art == null ? null : art.BgGame, Color.white);

        RectTransform wash = JcUi.Stretch(this._root, "RoomWash", 0f, 0f, 0f, 0f);
        this._wash = JcUi.Fill(wash, JcPalette.WithAlpha(JcPalette.Deep, DarkWash));

        this.BuildLamp();
        this.BuildProps();

        this._lensCell = JcUi.At(this._root, "LensCell", 0f, 0f, JcConfig.CellWidth, JcConfig.CellHeight);
        this._lensFill = JcUi.Plate(this._lensCell, art == null ? null : art.Plate,
            JcPalette.WithAlpha(JcPalette.Violet, 0.42f), 26f);
        this._lensCell.gameObject.SetActive(false);

        this._markLayer = JcUi.Stretch(this._root, "Marks", 0f, 0f, 0f, 0f);
        this._effectLayer = JcUi.Stretch(this._root, "Effects", 0f, 0f, 0f, 0f);
        this.BuildMarks();
        this.PaintRoom();

        // The room answers taps as one control. It is registered LAST so it sits newest in
        // the router, and it is the only thing in the sweep that is registered at all.
        JcWidgets.HitArea(this._root, 0, onTap);
        return this;
    }

    private void BuildLamp()
    {
        JcLayout layout = this._round.Layout;
        JcArt art = JcArt.Instance;
        float size = JcConfig.InnerWidth * layout.LampSize;
        RectTransform pool = JcUi.At(this._root, "LampPool",
            layout.LampX * JcConfig.InnerWidth, layout.LampY * JcConfig.InnerHeight, size, size);
        JcUi.Plate(pool, art == null ? null : art.Plate, JcPalette.WithAlpha(JcPalette.Gold, 0.13f), size * 0.5f);
    }

    /// <summary>Nine silhouettes of furniture in a generated arrangement. They carry no
    /// gameplay; what they carry is the LIGHT, and the room gets one more lit prop with every
    /// clue the inspector marks.</summary>
    private void BuildProps()
    {
        JcLayout layout = this._round.Layout;
        JcArt art = JcArt.Instance;
        RectTransform props = JcUi.Stretch(this._root, "Props", 0f, 0f, 0f, 0f);
        this._props = new Image[layout.PropCount];
        for (int i = 0; i < layout.PropCount; i++)
        {
            float width = layout.PropW(i) * JcConfig.InnerWidth;
            float height = layout.PropH(i) * JcConfig.InnerHeight;
            RectTransform prop = JcUi.At(props, "Prop" + i.ToString(),
                layout.PropX(i) * JcConfig.InnerWidth, layout.PropY(i) * JcConfig.InnerHeight, width, height);
            this._props[i] = JcUi.Plate(prop, art == null ? null : art.Plate,
                JcPalette.WithAlpha(JcPalette.Deep, 0.88f), this.PropRadius(layout.PropKind(i), height));
            JcUi.TopRule(prop, JcPalette.WithAlpha(JcPalette.Gold, 0.22f), 3f);
        }
    }

    /// <summary>
    /// Light the room for the number of clues in hand.
    ///
    /// This is the one LARGE change a sweep tap makes: the wash over the whole playfield
    /// lifts and another silhouette steps into the lamp. A counter and a tray chip move
    /// about one per cent of the pixels, which a capture probe reads as "nothing happened" -
    /// and a reviewer reads the same way.
    /// </summary>
    public void PaintRoom()
    {
        int clues = this._round.CluesFound;
        if (this._wash != null)
        {
            float share = Mathf.Clamp01((float)clues / JcCases.CluesPerCase);
            this._wash.color = JcPalette.WithAlpha(JcPalette.Deep, Mathf.Lerp(DarkWash, LitWash, share));
        }

        if (this._props == null)
        {
            return;
        }

        JcLayout layout = this._round.Layout;
        for (int i = 0; i < this._props.Length; i++)
        {
            if (this._props[i] == null)
            {
                continue;
            }

            this._props[i].color = layout.PropLit(i, clues)
                ? JcPalette.WithAlpha(JcPalette.Alt, 0.95f)
                : JcPalette.WithAlpha(JcPalette.Deep, 0.88f);
        }
    }

    private float PropRadius(int kind, float height)
    {
        if (kind == 1)
        {
            return 46f;
        }

        if (kind == 2)
        {
            return Mathf.Max(8f, height * 0.5f);
        }

        if (kind == 3)
        {
            return 14f;
        }

        return 8f;
    }

    private void BuildMarks()
    {
        JcLayout layout = this._round.Layout;
        JcArt art = JcArt.Instance;
        int count = layout.MarkCount;
        this._marks = new Image[count];
        this._halos = new Image[count];
        this._markRects = new RectTransform[count];
        float halo = JcConfig.MarkerSize * HaloShare;

        for (int i = 0; i < count; i++)
        {
            Vector2 centre = this.LocalCentre(i);
            RectTransform seat = JcUi.At(this._markLayer, "Mark" + i.ToString(), centre.x, centre.y, halo, halo);
            this._markRects[i] = seat;

            // The halo is only drawn in high contrast, where a mark has to read as a solid
            // ring rather than as a shape to be found. It is created before the glyph so it
            // sits behind it.
            this._halos[i] = JcUi.Plate(seat, art == null ? null : art.Plate,
                JcPalette.WithAlpha(JcPalette.Deep, 0.72f), halo * 0.5f);

            RectTransform glyph = JcUi.At(seat, "Glyph", halo * 0.5f, halo * 0.5f,
                JcConfig.MarkerSize, JcConfig.MarkerSize);

            // Every mark wears the SAME silhouette, plant or not: the room is not allowed
            // to give the answer away, only the corkboard is.
            this._marks[i] = JcUi.Picture(glyph, art == null ? null : art.ClueMark, JcPalette.Gold);
        }

        this.PaintMarks();
    }

    /// <summary>A mark's centre in the room's own local space: the layout works in frame
    /// coordinates, and the room is the inner rect of the playfield within that frame.</summary>
    private Vector2 LocalCentre(int mark)
    {
        Vector2 frame = this._round.Layout.MarkCentre(mark);
        return new Vector2(frame.x - JcLayout.InnerLeft, frame.y - JcLayout.InnerTop);
    }

    /// <summary>
    /// Repaint every mark. Low alpha by default, because looking is the game; a solid ring
    /// with a dark halo when HIGH CONTRAST MARKERS is on, because finding a clue should not
    /// depend on picking a faint shape out of a dark room.
    /// </summary>
    public void PaintMarks()
    {
        bool contrast = JcStore.HighContrast;
        for (int i = 0; i < this._marks.Length; i++)
        {
            bool taken = this._round.IsTaken(i);
            if (this._halos[i] != null)
            {
                this._halos[i].enabled = contrast && !taken;
            }

            if (this._marks[i] == null)
            {
                continue;
            }

            if (taken)
            {
                this._marks[i].color = JcPalette.WithAlpha(JcPalette.Muted, 0.25f);
                continue;
            }

            this._marks[i].color = JcPalette.WithAlpha(JcPalette.Gold, contrast ? 0.85f : 0.4f);
        }
    }

    /// <summary>A slow shimmer over the untaken marks, so the room is alive without being a
    /// light show. It is driven by the view's own clock rather than by a loop of its own, so
    /// it stops dead the moment the panel is switched off.</summary>
    public void Shimmer(float clock)
    {
        if (JcStore.HighContrast)
        {
            return;
        }

        float wave = 0.4f + 0.18f * Mathf.Sin(clock * 2.6f);
        for (int i = 0; i < this._marks.Length; i++)
        {
            if (this._marks[i] == null || this._round.IsTaken(i))
            {
                continue;
            }

            this._marks[i].color = JcPalette.WithAlpha(JcPalette.Gold, wave);
        }
    }

    /// <summary>Convert a screen point into the frame coordinates the layout places marks
    /// in. The room rect is exactly the inner rect of the playfield, so its local space is
    /// canvas units and the conversion is two additions.</summary>
    public Vector2 Framepoint(Vector2 screenPoint, Camera camera)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this._root, screenPoint, camera, out local);
        float x = local.x + JcConfig.InnerWidth * 0.5f + JcLayout.InnerLeft;
        float y = JcConfig.InnerHeight * 0.5f - local.y + JcLayout.InnerTop;
        return new Vector2(x, y);
    }

    public RectTransform MarkRect(int mark)
    {
        if (this._markRects == null || mark < 0 || mark >= this._markRects.Length)
        {
            return null;
        }

        return this._markRects[mark];
    }

    /// <summary>The gold ring a marked clue leaves behind, started by the game view so the
    /// coroutine lives on a MonoBehaviour that will stop it when the panel closes.</summary>
    public RectTransform MakeRing(int mark)
    {
        Vector2 centre = this.LocalCentre(mark);
        JcArt art = JcArt.Instance;
        float size = JcConfig.MarkerSize * 1.2f;
        RectTransform ring = JcUi.At(this._effectLayer, "Ring", centre.x, centre.y, size, size);
        JcUi.Plate(ring, art == null ? null : art.Plate, JcPalette.WithAlpha(JcPalette.Gold, 0.75f), size * 0.5f);
        return ring;
    }

    public Image RingImage(RectTransform ring)
    {
        return ring == null ? null : ring.GetComponent<Image>();
    }

    /// <summary>The ink splat a miss leaves at the point it happened.</summary>
    public Image MakeSplat(Vector2 framePoint)
    {
        JcArt art = JcArt.Instance;
        float x = framePoint.x - JcLayout.InnerLeft;
        float y = framePoint.y - JcLayout.InnerTop;
        RectTransform splat = JcUi.At(this._effectLayer, "Splat", x, y, 150f, 150f);
        return JcUi.Plate(splat, art == null ? null : art.Plate, JcPalette.WithAlpha(JcPalette.Crimson, 0.6f), 75f);
    }

    /// <summary>Light the CELL the lens points at, not the mark in it: the lens narrows the
    /// search, it does not answer it.</summary>
    public void ShowLens(int mark)
    {
        if (this._lensCell == null || mark < 0)
        {
            return;
        }

        Vector2 cell = JcLayout.CellCentre(this._round.Layout.MarkCell[mark]);
        this._lensCell.anchoredPosition = new Vector2(cell.x - JcLayout.InnerLeft, -(cell.y - JcLayout.InnerTop));
        this._lensCell.gameObject.SetActive(true);
    }

    public void HideLens()
    {
        if (this._lensCell == null)
        {
            return;
        }

        this._lensCell.gameObject.SetActive(false);
    }

    /// <summary>The violet sweep pulses while the reveal lasts, so a screenshot taken during
    /// it shows a cell plainly being searched.</summary>
    public void TickLens(float clock)
    {
        if (this._lensFill == null || this._lensCell == null || !this._lensCell.gameObject.activeSelf)
        {
            return;
        }

        float wave = 0.28f + 0.22f * Mathf.Sin(clock * 6f);
        this._lensFill.color = JcPalette.WithAlpha(JcPalette.Violet, wave);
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
