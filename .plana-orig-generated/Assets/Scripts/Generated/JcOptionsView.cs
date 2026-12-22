using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Four settings, each of which really changes how a case plays, each of which is saved,
/// and each of which shows what it did in the row it lives on.
///
/// There is no sound row, no volume slider and no speaker icon: this game has no audio at
/// all, and a switch with nothing behind it is worse than an empty space - the player taps
/// it, something moves, and nothing happens.
/// </summary>
public sealed class JcOptionsView : MonoBehaviour
{
    private static float AboutCardY { get; } = 1700f;

    private static float AboutCardHeight { get; } = 260f;

    private bool _built;
    private RectTransform _frame;
    private RectTransform _body;
    private JcModal _modal;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildPage();
    }

    private void BuildPage()
    {
        RectTransform root = this.transform as RectTransform;
        if (root == null)
        {
            return;
        }

        this._frame = JcWidgets.PageShell(root, JcConfig.Settings, () => this.OnBack());
        this._body = JcUi.Stretch(this._frame, "Body", 0f, 0f, 0f, 0f);
        JcWidgets.Footer(this._frame, JcConfig.Menu, () => this.OnBack());
        this._modal = new JcModal().Init(root);
    }

    private void Refresh()
    {
        if (this._body == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._body);
        }

        JcUi.Clear(this._body);
        this.BuildRows();
        this.BuildResetRow();
        this.BuildAboutCard();
        this.HideModal();
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    private void BuildRows()
    {
        new JcToggleRow().Build(this._body, JcConfig.OptionFirstRowY, JcToggleRow.KindContrast,
            "HIGH CONTRAST MARKS", "SOLID RINGS INSTEAD OF A FAINT SHIMMER",
            JcStore.HighContrast, on => JcStore.SetHighContrast(on));

        new JcToggleRow().Build(this._body, JcConfig.OptionFirstRowY + JcConfig.OptionRowPitch,
            JcToggleRow.KindTargets,
            "LARGE TAP TARGETS", "A WIDER RADIUS AROUND EVERY MARK",
            JcStore.LargeTargets, on => JcStore.SetLargeTargets(on));

        new JcToggleRow().Build(this._body, JcConfig.OptionFirstRowY + JcConfig.OptionRowPitch * 2f,
            JcToggleRow.KindAssist,
            "LINK ASSIST", "A DRAG SNAPS TO A NEARBY PIN",
            JcStore.LinkAssist, on => JcStore.SetLinkAssist(on));
    }

    /// <summary>The destructive one, which asks first. It is a key rather than a switch,
    /// because there is nothing to switch back.</summary>
    private void BuildResetRow()
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform seat = JcUi.At(this._body, "ResetRow", JcConfig.CanvasHalf,
            JcConfig.OptionFirstRowY + JcConfig.OptionRowPitch * 3f,
            JcConfig.PageWidth, JcConfig.OptionRowHeight);
        RectTransform body = JcWidgets.Card(seat, 28f);
        float width = JcConfig.PageWidth - 6f;
        float height = JcConfig.OptionRowHeight - 6f;

        float keyWidth = 320f;
        float keyCentre = width - 34f - keyWidth * 0.5f;
        float textLeft = 44f;
        float textWidth = keyCentre - keyWidth * 0.5f - 30f - textLeft;

        RectTransform title = JcUi.At(body, "Title", textLeft + textWidth * 0.5f, 68f, textWidth, 54f);
        TextMeshProUGUI titleLabel = JcUi.Label(title, font, "RESET DOSSIER", JcConfig.BodySize, JcPalette.Paper);
        JcText.Align(titleLabel, TextAlignmentOptions.Left);

        RectTransform note = JcUi.At(body, "Note", textLeft + textWidth * 0.5f, 128f, textWidth, 52f);
        TextMeshProUGUI noteLabel = JcUi.Label(note, font, "CLEARS RANKS, SCORES AND THE VAULT",
            JcConfig.LabelSize, JcPalette.Muted);
        JcText.Align(noteLabel, TextAlignmentOptions.Left);

        RectTransform key = JcUi.At(body, "ResetKey", keyCentre, height * 0.5f, keyWidth, JcWidgets.TouchFloor);
        JcWidgets.Secondary(key, "RESET", JcConfig.BodySize, 0, () => this.AskReset());
    }

    /// <summary>What this game is and is not. It is the honest answer to the question a
    /// settings screen with no sound row invites, and it keeps the page from ending in a
    /// wide empty band.</summary>
    private void BuildAboutCard()
    {
        JcArt art = JcArt.Instance;
        RectTransform seat = JcUi.At(this._body, "AboutCard", JcConfig.CanvasHalf, AboutCardY,
            JcConfig.PageWidth, AboutCardHeight);
        RectTransform body = JcWidgets.Card(seat, 28f);
        float width = JcConfig.PageWidth - 6f;

        RectTransform title = JcUi.At(body, "AboutTitle", width * 0.5f, 68f, width - 80f, 56f);
        JcUi.Label(title, art == null ? null : art.Font, "HOW THIS GAME PLAYS",
            JcConfig.BodySize, JcPalette.Gold);

        RectTransform note = JcUi.At(body, "AboutNote", width * 0.5f, 164f, width - 60f, 128f);
        JcUi.Label(note, art == null ? null : art.Font,
            "FULLY OFFLINE  ·  NO ADS  ·  NO PURCHASES" + JcConfig.Br
            + "CASE POINTS ARE A SCORE, NOT MONEY" + JcConfig.Br
            + "THERE IS NO AUDIO, SO THERE IS NO SOUND SWITCH",
            JcConfig.LabelSize, JcPalette.PaperSoft);
    }

    private void AskReset()
    {
        this._modal.Show("CLEAR THE DOSSIER", "EVERY RANK, SCORE AND VAULT ENTRY GOES",
            "THE THREE PLAY SETTINGS ARE KEPT", JcPalette.Crimson,
            new string[] { "RESET", "KEEP" }, index => this.OnResetKey(index));
    }

    private void OnResetKey(int index)
    {
        this.HideModal();
        if (index != 0)
        {
            return;
        }

        JcStore.ResetDossier();
        this.OnBack();
    }

    private void HideModal()
    {
        if (this._modal == null)
        {
            return;
        }

        this._modal.Hide();
    }

    private void OnBack()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
