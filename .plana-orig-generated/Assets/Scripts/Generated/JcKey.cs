using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One built control, handed back whole: its rect, its Button, the plate behind it and the
/// caption on it.
///
/// Whole rather than a bare Button because a disabled state has to be VISIBLE. LENS spends
/// most of a case with no charges left and ACCUSE is unavailable until the chain is strung;
/// a key that dims its plate and its caption tells the player why nothing happened, while a
/// key that only stops responding reads as a broken app.
/// </summary>
public sealed class JcKey
{
    public RectTransform Rect { get; private set; }

    public Button Button { get; private set; }

    public Image Fill { get; private set; }

    public TextMeshProUGUI Caption { get; private set; }

    private Color _fillOn;
    private Color _textOn;
    private Color _fillOff;
    private Color _textOff;

    public JcKey Init(RectTransform rect, Button button, Image fill, TextMeshProUGUI caption,
                      Color fillOn, Color textOn, Color fillOff, Color textOff)
    {
        this.Rect = rect;
        this.Button = button;
        this.Fill = fill;
        this.Caption = caption;
        this._fillOn = fillOn;
        this._textOn = textOn;
        this._fillOff = fillOff;
        this._textOff = textOff;
        return this;
    }

    public void SetUsable(bool usable)
    {
        if (this.Button != null)
        {
            this.Button.interactable = usable;
        }

        if (this.Fill != null)
        {
            this.Fill.color = usable ? this._fillOn : this._fillOff;
        }

        if (this.Caption != null)
        {
            this.Caption.color = usable ? this._textOn : this._textOff;
        }
    }

    /// <summary>Repaint a key that stays usable: the chosen page of the vault against the
    /// one that is not.</summary>
    public void SetSelected(bool selected, Color fillOn, Color textOn, Color fillOff, Color textOff)
    {
        if (this.Fill != null)
        {
            this.Fill.color = selected ? fillOn : fillOff;
        }

        if (this.Caption != null)
        {
            this.Caption.color = selected ? textOn : textOff;
        }
    }

    public void SetText(string value)
    {
        JcText.SetText(this.Caption, value);
    }

    public void SetFill(Color colour)
    {
        if (this.Fill != null)
        {
            this.Fill.color = colour;
        }
    }

    public void SetActive(bool active)
    {
        if (this.Rect == null)
        {
            return;
        }

        if (this.Rect.gameObject.activeSelf != active)
        {
            this.Rect.gameObject.SetActive(active);
        }
    }
}
