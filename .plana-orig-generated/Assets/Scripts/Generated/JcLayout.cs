using UnityEngine;

/// <summary>
/// One generated case, frozen: where every mark sits in the room, what each of them turns
/// out to be, the chain the corkboard has to be strung into, and how the room is dressed
/// and lit.
///
/// Nothing in here is written out as a constant anywhere - it all comes from the seed of
/// the attempt - so two attempts at the same room differ in the marks, the chain and the
/// furniture, not merely in a number in the HUD.
///
/// It also owns the arithmetic that turns a cell index into a CANVAS POSITION. That matters
/// beyond drawing: the capture scenario and the offline layout mirror read a mark's
/// position out of this method, so the taps in the review album are solved from the code
/// that places the marks rather than estimated from a picture.
/// </summary>
public sealed class JcLayout
{
    public int Seed { get; private set; }

    public int CaseIndex { get; private set; }

    public int Attempt { get; private set; }

    /// <summary>True when every generated candidate failed its checks and the hand-written
    /// layout was used. It is a guarantee, not the game: on a healthy generator it is never
    /// seen, which is why the headless sweep reports its rate.</summary>
    public bool Fallback { get; private set; }

    /// <summary>The sweep cell of each mark, 0..14, all distinct.</summary>
    public int[] MarkCell { get; private set; }

    /// <summary>Whether each mark turns out to be a plant. The player cannot see this until
    /// the corkboard: both wear the same silhouette.</summary>
    public bool[] MarkPlant { get; private set; }

    /// <summary>The tag each mark carries onto the board.</summary>
    public int[] MarkTag { get; private set; }

    private float[] _jitterX;
    private float[] _jitterY;

    /// <summary>The five tags of the chain, in the order they have to be strung.</summary>
    public int[] Chain { get; private set; }

    public int PropCount { get; } = 9;

    private int[] _propKind;
    private int[] _propRank;
    private float[] _propX;
    private float[] _propY;
    private float[] _propW;
    private float[] _propH;

    /// <summary>Where the lamp pool falls in the room, as a share of the inner rect, and
    /// how wide it spreads. It is the biggest single difference between two attempts.</summary>
    public float LampX { get; private set; }

    public float LampY { get; private set; }

    public float LampSize { get; private set; }

    public int MarkCount
    {
        get { return this.MarkCell == null ? 0 : this.MarkCell.Length; }
    }

    public int PlantCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < this.MarkCount; i++)
            {
                if (this.MarkPlant[i])
                {
                    count = count + 1;
                }
            }

            return count;
        }
    }

    public JcLayout Init(int caseIndex, int attempt, int seed, bool fallback,
                         int[] cells, bool[] plants, int[] tags,
                         float[] jitterX, float[] jitterY, int[] chain)
    {
        this.CaseIndex = caseIndex;
        this.Attempt = attempt;
        this.Seed = seed;
        this.Fallback = fallback;
        this.MarkCell = cells;
        this.MarkPlant = plants;
        this.MarkTag = tags;
        this._jitterX = jitterX;
        this._jitterY = jitterY;
        this.Chain = chain;
        return this;
    }

    public JcLayout WithDressing(int[] kind, int[] rank, float[] x, float[] y, float[] w, float[] h,
                                 float lampX, float lampY, float lampSize)
    {
        this._propKind = kind;
        this._propRank = rank;
        this._propX = x;
        this._propY = y;
        this._propW = w;
        this._propH = h;
        this.LampX = lampX;
        this.LampY = lampY;
        this.LampSize = lampSize;
        return this;
    }

    public int PropKind(int index)
    {
        return this._propKind == null ? 0 : this._propKind[index];
    }

    /// <summary>Where this prop stands in the order the room lights up. Rank 0 and 1 are lit
    /// from the first frame; every clue found lights the next one.</summary>
    public int PropRank(int index)
    {
        return this._propRank == null ? index : this._propRank[index];
    }

    /// <summary>Whether this prop is lit with <paramref name="clues"/> of the room's clues
    /// in hand.</summary>
    public bool PropLit(int index, int clues)
    {
        return this.PropRank(index) <= 1 + clues;
    }

    public float PropX(int index)
    {
        return this._propX == null ? 0.5f : this._propX[index];
    }

    public float PropY(int index)
    {
        return this._propY == null ? 0.5f : this._propY[index];
    }

    public float PropW(int index)
    {
        return this._propW == null ? 0.2f : this._propW[index];
    }

    public float PropH(int index)
    {
        return this._propH == null ? 0.2f : this._propH[index];
    }

    // -- geometry -----------------------------------------------------------

    /// <summary>The left edge of the sweep grid, in canvas units from the frame's left.</summary>
    public static float InnerLeft
    {
        get { return JcConfig.CanvasHalf - JcConfig.InnerWidth * 0.5f; }
    }

    /// <summary>The top edge of the sweep grid, in canvas units down from the frame's top.</summary>
    public static float InnerTop
    {
        get { return JcConfig.FieldTop + JcConfig.FieldInset; }
    }

    public static int CellColumn(int cell)
    {
        return cell % JcConfig.SweepColumns;
    }

    public static int CellRow(int cell)
    {
        return cell / JcConfig.SweepColumns;
    }

    public static Vector2 CellCentre(int cell)
    {
        float x = InnerLeft + (CellColumn(cell) + 0.5f) * JcConfig.CellWidth;
        float y = InnerTop + (CellRow(cell) + 0.5f) * JcConfig.CellHeight;
        return new Vector2(x, y);
    }

    /// <summary>
    /// Where mark <paramref name="index"/> actually sits, in canvas units: x from the
    /// frame's left edge, y DOWN from the frame's top edge.
    ///
    /// The jitter is a share of the cell, and the share times the cell half-size plus the
    /// mark's own half-size stays inside the cell on both axes - which is why two marks can
    /// never overlap and why the nearest-mark test that resolves a tap is never ambiguous.
    /// </summary>
    public Vector2 MarkCentre(int index)
    {
        Vector2 centre = CellCentre(this.MarkCell[index]);
        float dx = this._jitterX[index] * JcConfig.CellWidth * JcConfig.MarkerJitter;
        float dy = this._jitterY[index] * JcConfig.CellHeight * JcConfig.MarkerJitter;
        return new Vector2(centre.x + dx, centre.y + dy);
    }

    /// <summary>The mark nearest to a point, and how far away it is. The sweep resolves a
    /// tap with this rather than with a per-mark hit box, so a tap between two marks always
    /// goes to the closer one instead of to whichever was drawn last.</summary>
    public int NearestMark(Vector2 point, bool[] taken, out float distance)
    {
        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < this.MarkCount; i++)
        {
            if (taken != null && taken[i])
            {
                continue;
            }

            float d = Vector2.Distance(point, this.MarkCentre(i));
            if (d < bestDistance)
            {
                bestDistance = d;
                best = i;
            }
        }

        distance = bestDistance;
        return best;
    }

    /// <summary>The first mark that is a real clue and has not been found yet - what the
    /// lens points at.</summary>
    public int FirstUnfoundClue(bool[] taken)
    {
        for (int i = 0; i < this.MarkCount; i++)
        {
            if (this.MarkPlant[i])
            {
                continue;
            }

            if (taken != null && taken[i])
            {
                continue;
            }

            return i;
        }

        return -1;
    }

    /// <summary>The first mark of any kind that has not been taken - what the idle backstop
    /// resolves when the player has stopped playing.</summary>
    public int FirstUntakenMark(bool[] taken)
    {
        for (int i = 0; i < this.MarkCount; i++)
        {
            if (taken == null || !taken[i])
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>The position of this layout's tag in the chain, or -1 for a plant tag. The
    /// board asks this to decide whether two cards are consecutive.</summary>
    public int ChainPlace(int tag)
    {
        for (int i = 0; i < this.Chain.Length; i++)
        {
            if (this.Chain[i] == tag)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>A short printable signature, used by the headless sweep to count how many
    /// distinct cases the generator really produces.</summary>
    public string Signature()
    {
        string text = "";
        for (int i = 0; i < this.MarkCount; i++)
        {
            text = text + this.MarkCell[i].ToString() + (this.MarkPlant[i] ? "p" : "c") + ".";
        }

        text = text + "|";
        for (int i = 0; i < this.Chain.Length; i++)
        {
            text = text + this.Chain[i].ToString() + ".";
        }

        return text;
    }
}
