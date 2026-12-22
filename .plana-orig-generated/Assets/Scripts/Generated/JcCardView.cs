using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One piece of evidence, pinned to the corkboard.
///
/// A card is the first place in the game that tells the truth about a mark: in the room
/// every mark wears the same gold silhouette, and only here does it turn out to be a real
/// clue with a place in the chain or a plant somebody left to be believed. That reveal is
/// the whole reason the sweep is worth doing carefully.
///
/// It is not a MonoBehaviour. The board owns a plain array of these and asks each one to
/// repaint itself, so there is no scene object whose binding a renaming pass could orphan.
/// </summary>
public sealed class JcCardView
{
    private RectTransform _rect;
    private Image _fill;
    private Image _rim;
    private Image _plant;
    private TextMeshProUGUI _word;
    private Color _tint;
    private int _mark;

    public RectTransform Rect
    {
        get { return this._rect; }
    }

    public int Mark
    {
        get { return this._mark; }
    }

    /// <summary>
    /// Build the card at a point on the board. The rim is drawn FIRST and the body inside
    /// it, so the tag word can never be laid over the rim and clipped by it; the pin is
    /// drawn after the body and before the word, which is the order the eye reads them in.
    /// </summary>
    public JcCardView Build(RectTransform parent, int mark, int tag, bool plant, float centreX, float centreY)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        Sprite plate = art == null ? null : art.Plate;
        this._mark = mark;
        this._tint = JcTags.Tint(tag);

        this._rect = JcUi.At(parent, "Card" + mark.ToString(), centreX, centreY,
            JcConfig.CardWidth, JcConfig.CardHeight);
        this._rim = JcUi.Plate(this._rect, plate, JcPalette.Border, 22f);
        RectTransform body = JcUi.Stretch(this._rect, "Body", 4f, 4f, 4f, 4f);
        this._fill = JcUi.Plate(body, plate, this._tint, 18f);
        JcUi.TopRule(body, JcPalette.WithAlpha(JcPalette.Paper, 0.35f), 4f);

        float bodyWidth = JcConfig.CardWidth - 8f;
        float bodyHeight = JcConfig.CardHeight - 8f;

        RectTransform pin = JcUi.At(body, "Pin", bodyWidth * 0.5f, 42f, 56f, 56f);
        JcUi.Picture(pin, art == null ? null : art.Pin, JcPalette.GoldSoft);

        RectTransform wordRect = JcUi.At(body, "Word", bodyWidth * 0.5f, 110f, bodyWidth - 16f, 54f);
        this._word = JcUi.Label(wordRect, font, JcTags.Word(tag), JcConfig.BodySize, JcPalette.Paper);

        RectTransform noteRect = JcUi.At(body, "Note", bodyWidth * 0.5f, 176f, bodyWidth - 12f, 72f);
        TextMeshProUGUI note = JcUi.Label(noteRect, font, JcTags.Note(tag), JcConfig.LabelSize, JcPalette.Paper);
        note.color = JcPalette.WithAlpha(JcPalette.Paper, 0.82f);

        RectTransform plantRect = JcUi.At(body, "Plant", bodyWidth - 34f, 32f, 44f, 44f);
        this._plant = JcUi.Picture(plantRect, art == null ? null : art.PlantMark, JcPalette.Crimson);
        this._plant.enabled = plant && this._plant.sprite != null;
        return this;
    }

    /// <summary>Where this card's centre sits in its parent's local space, which is what the
    /// yarn is strung between.</summary>
    public Vector2 Centre
    {
        get { return this._rect == null ? Vector2.zero : this._rect.anchoredPosition; }
    }

    public void SetSelected(bool selected)
    {
        if (this._rim == null)
        {
            return;
        }

        this._rim.color = selected ? JcPalette.Gold : JcPalette.Border;
    }

    /// <summary>A card already in the chain reads as settled: the rim goes gold and the
    /// body lifts, so a glance says which evidence is still loose.</summary>
    public void SetLinked(bool linked)
    {
        if (this._rim == null || this._fill == null)
        {
            return;
        }

        this._rim.color = linked ? JcPalette.WithAlpha(JcPalette.Gold, 0.9f) : JcPalette.Border;
        this._fill.color = linked ? JcPalette.Lifted(this._tint, 0.18f) : this._tint;
    }

    /// <summary>A discarded card leaves the board. It is switched OFF rather than tinted
    /// transparent: an alpha a later path forgets to restore is invisible and impossible to
    /// spot (C.90).</summary>
    public void SetDiscarded(bool discarded)
    {
        if (this._rect == null)
        {
            return;
        }

        if (this._rect.gameObject.activeSelf == !discarded)
        {
            return;
        }

        this._rect.gameObject.SetActive(!discarded);
    }

    public void SetWord(string value)
    {
        JcText.SetText(this._word, value);
    }
}
