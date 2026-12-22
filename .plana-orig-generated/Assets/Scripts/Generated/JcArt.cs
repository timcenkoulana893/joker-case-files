using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity serializes an asset by GUID, so these bindings survive every renaming pass -
/// which is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five themed sprites are the five things a case is made of: the clue that is real,
/// the plant that is not, the folder a piece of evidence travels in, the brass pin it hangs
/// from and the bin the plants go into. The two button plates are drawn PICTURES with their
/// own painted bodies and borders, not transparent-centred 9-slices, so no control is cut
/// from them - chrome comes from the engine plate, which is the only surface guaranteed to
/// take this palette cleanly.
/// </summary>
public sealed class JcArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;
    [SerializeField] private Sprite _bgMain;
    [SerializeField] private Sprite _bgGame;
    [SerializeField] private Sprite _logo;
    [SerializeField] private Sprite _iconHome;
    [SerializeField] private Sprite _iconPause;
    [SerializeField] private Sprite _clueMark;
    [SerializeField] private Sprite _plantMark;
    [SerializeField] private Sprite _folder;
    [SerializeField] private Sprite _pin;
    [SerializeField] private Sprite _binGlyph;
    [SerializeField] private Sprite _buttonRect;
    [SerializeField] private Sprite _buttonRound;
    [SerializeField] private Sprite _plate;
    [SerializeField] private TMP_FontAsset _font;

    public static JcArt Instance { get; private set; }

    /// <summary>The abstract case mark. It carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconBack { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The gold mark a real clue wears. On the scene it is drawn at low alpha, so
    /// looking is rewarded and the frame is not a light show.</summary>
    public Sprite ClueMark { get { return this._clueMark; } }

    /// <summary>The plant. The SAME silhouette family as the clue mark on purpose - the
    /// player cannot tell them apart until the corkboard.</summary>
    public Sprite PlantMark { get { return this._plantMark; } }

    public Sprite Folder { get { return this._folder; } }

    public Sprite Pin { get { return this._pin; } }

    public Sprite BinGlyph { get { return this._binGlyph; } }

    /// <summary>The engine 9-slice every plate, card, chip and bar is cut from. A project
    /// where it fails to resolve still draws crisp rectangles, which suits inked card stock
    /// well enough.</summary>
    public Sprite Plate { get { return this._plate; } }

    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling, even though chrome is cut from the engine plate.</summary>
    public Sprite ButtonRect { get { return this._buttonRect; } }

    public Sprite ButtonRound { get { return this._buttonRound; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>The room a case is worked in: the one full backdrop the art contract really
    /// draws.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The inspector's study, behind the hub and every secondary page.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The interrogation room the brand card stands in.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgMain); } }

    /// <summary>The mark one evidence slot wears, by what the round says is in it.</summary>
    public Sprite MarkFor(bool plant)
    {
        if (plant)
        {
            return this._plantMark;
        }

        return this._clueMark;
    }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// A tiny sprite spread over 2400 units is a blurry smear, and no gate catches that, so
    /// anything below the floor is refused here and the room art is used instead.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= JcConfig.BackdropFloorPx;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }
}
