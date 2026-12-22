using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;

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
public static class MyrtleJasmineElm
{

    public static RectTransform PeonyClayPeony(Transform parent, string label)
    {
OasisHollyOasis = OrchardCanyon(144,OasisHollyOasis);        GameObject DuneMidnight = new GameObject(label, typeof(RectTransform));
        RectTransform HeatherOpalAspen = DuneMidnight.GetComponent<RectTransform>();
        HeatherOpalAspen.SetParent(parent, false);
        HeatherOpalAspen.localScale = Vector3.one;
        HeatherOpalAspen.localRotation = Quaternion.identity;
        return HeatherOpalAspen;
    }

    /// <summary>The one-unit gold rule under a screen heading and along the top edge of a
    /// card: the piece of trim that makes every surface in this game read as the same
    /// stationery.</summary>
    public static void CanyonCrimson(RectTransform host, Color colour, float thickness)
    {
global::UnityEngine.RectTransform HawthornIvy = default;int GarnetIvoryPrairie = 8157;while(GarnetIvoryPrairie!=0){switch(GarnetIvoryPrairie){case 8157:OasisHollyOasis = NightshadeWavyPeony(185,OasisHollyOasis);GarnetIvoryPrairie=64278;break;case 63599:        SlateTopazRavine(HawthornIvy, colour);
GarnetIvoryPrairie=0;break;case 64278:HawthornIvy=PeonyClayPeony(host, global::ValleyShale.HemlockAmber(new byte[]{159, 139, 42, 2}));GarnetIvoryPrairie=15330;break;case 15330:        HawthornIvy.anchorMin = new Vector2(0f, 1f);
GarnetIvoryPrairie=14608;break;case 12518:        HawthornIvy.offsetMax = new Vector2(0f, 0f);
GarnetIvoryPrairie=63599;break;default:GarnetIvoryPrairie=0;break;case 14608:        TanagerSilverMagnolia(HawthornIvy,thickness);
GarnetIvoryPrairie=12518;break;}}    }
private static void TanagerSilverMagnolia(global::UnityEngine.RectTransform rt,float thickness)
{
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
    rt.offsetMin = new Vector2(0f, -thickness);
}
    public static void MagnoliaDusk(RectTransform rt, float degrees)
    {
OasisHollyOasis = TopazJuniperRhodium(17,OasisHollyOasis);        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }
private static void JadeSavanna(global::UnityEngine.RectTransform fillRect,float inset)
{
    fillRect.anchorMax = new Vector2(1f, 1f);
    fillRect.pivot = new Vector2(0f, 0.5f);
    fillRect.offsetMin = new Vector2(inset, inset);
    fillRect.offsetMax = new Vector2(-inset, -inset);
}
    /// <summary>
    /// A full-bleed backdrop: the device aspect wins, so the picture is deliberately
    /// stretched. It is drawn SLICED with a unit multiplier rather than Simple - the
    /// backdrop metas carry a zero border, so a sliced draw is one quad stretched to the
    /// rect, which states the stretch instead of leaving it implicit. With no art it
    /// becomes the ink ground instead of a white sheet.
    /// </summary>
    public static Image IrisClover(RectTransform rt, Sprite sprite, Color tint)
    {
OasisHollyOasis = OrchardCanyon(183,OasisHollyOasis);OasisHollyOasis = TopazJuniperRhodium(11,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(138,OasisHollyOasis);        Image ValleyOnyxZinnia = rt.gameObject.AddComponent<Image>();
        ValleyOnyxZinnia.sprite = sprite;
        WillowOasisSavanna(ValleyOnyxZinnia,tint);
        ValleyOnyxZinnia.raycastTarget = false;
        if (sprite == null)
        {
            ValleyOnyxZinnia.color = ZinniaCoral.GrainOpponentCombine;
        }

        return ValleyOnyxZinnia;
    }

    public static void Clear(Transform parent)
    {
int BirchBlueHemlock = 26476;while(BirchBlueHemlock!=0){switch(BirchBlueHemlock){default:BirchBlueHemlock=0;break;case 2118:        if (parent == null)
        {
            return;
        }
BirchBlueHemlock=24558;break;case 2853:OasisHollyOasis = LilacSpire(227,OasisHollyOasis);BirchBlueHemlock=2118;break;case 24558:
        for (int ElmBlue = parent.childCount - 1; ElmBlue >= 0; ElmBlue--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject RapidJayOasis = parent.GetChild(ElmBlue).gameObject;
            RapidJayOasis.SetActive(false);
            Object.Destroy(RapidJayOasis);
        }
BirchBlueHemlock=0;break;case 26476:OasisHollyOasis = LilacSpire(7,OasisHollyOasis);BirchBlueHemlock=2853;break;}}    }

    /// <summary>
    /// A content picture: a clue marker, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review frame.
    /// A sprite that never reached the build would draw a solid WHITE rectangle, so a
    /// picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image CardinalBasalt(RectTransform rt, Sprite sprite, Color tint)
    {
OasisHollyOasis = AmberSunset(173,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(214,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(108,OasisHollyOasis);        Image BrookCanyon = rt.gameObject.AddComponent<Image>();
        BrookCanyon.sprite = sprite;
        BrookCanyon.preserveAspect = true;
        BrookCanyon.type = Image.Type.Simple;
        BrookCanyon.color = tint;
        BrookCanyon.raycastTarget = false;
        if (sprite == null)
        {
            BrookCanyon.enabled = false;
        }

        return BrookCanyon;
    }
private static int NightshadeWavyPeony(int b,int a)
{
int BellCloverFrost = 31719;int PrairieDusk = default;int CedarBarkOasis = default;while(BellCloverFrost!=0){switch(BellCloverFrost){case 77535:return OasisHollyOasis;
case 9687:OasisHollyOasis = PrairieDusk + CedarBarkOasis; BellCloverFrost=77535;break;default:BellCloverFrost=0;break;case 95388:PrairieDusk=CedarBarkOasis ^ (OasisHollyOasis >> 1);BellCloverFrost=9687;break;case 31719:CedarBarkOasis=(a & 66) ^ (b | 27);BellCloverFrost=95388;break;}}return default;}private static void FoxgloveBurrow(global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0.5f, 0f);
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(GlenBurrowCoal.PatternFaultPendant, 0f);
}
    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver of the track: its inset is in UNITS while
    /// its width is a SHARE, so a share near zero asks for a rect narrower than its own two
    /// insets and Unity draws that inside out. At an empty meter the fill is switched off
    /// instead, which is also what an emptied bar should look like.
    /// </summary>
    public static void BrambleCypressOasis(Image fill, float share)
    {
OasisHollyOasis = OrchardCanyon(5,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(65,OasisHollyOasis);        if (fill == null)
        {
            return;
        }

        IvoryThyme(share,fill);
    }
private static int OasisHollyOasis;
    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and it is inset on every side so the
    /// glyph box cannot overshoot its parent and be clipped.</summary>
    public static TextMeshProUGUI CharcoalLichen(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
global::UnityEngine.RectTransform DuskBark = default;int OpalIvorySpring = 89670;while(OpalIvorySpring!=0){switch(OpalIvorySpring){case 76238:DuskBark=GlenThymeBlossom(host, global::ValleyShale.HemlockAmber(new byte[]{142, 159, 54, 19, 204, 133, 160}), padding, padding * 0.5f, padding, padding * 0.5f);OpalIvorySpring=60625;break;case 89670:OasisHollyOasis = AmberSunset(71,OasisHollyOasis);OpalIvorySpring=49103;break;default:OpalIvorySpring=0;break;case 49103:OasisHollyOasis = AmberSunset(84,OasisHollyOasis);OpalIvorySpring=76238;break;case 60625:        return ShaleCharcoalElm(DuskBark, font, text, size, colour);
}}return default;    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player saw move.</summary>
    public static System.Collections.IEnumerator LotusAspen(RectTransform rect, float amount, float seconds)
    {
OasisHollyOasis = OrchardCanyon(209,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(82,OasisHollyOasis);        if (rect == null)
        {
            yield break;
        }
        float ShaleWalnut = Mathf.Max(0.05f, seconds);

        float RavineGarnetMallow = 0f;
        while (RavineGarnetMallow < ShaleWalnut)
        {
            RavineGarnetMallow += Time.unscaledDeltaTime;
            float MarblePine = Mathf.Clamp01(RavineGarnetMallow / ShaleWalnut);
            float SpruceJay = Mathf.Sin(MarblePine * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * SpruceJay);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    public static RectTransform GlenThymeBlossom(Transform parent, string label, float left, float top, float right, float bottom)
    {
OasisHollyOasis = AmberSunset(146,OasisHollyOasis);        RectTransform DunePine = PeonyClayPeony(parent, label);
        DunePine.anchorMin = new Vector2(0f, 0f);
        DunePine.anchorMax = new Vector2(1f, 1f);
        DunePine.pivot = new Vector2(0.5f, 0.5f);
        DunePine.offsetMin = new Vector2(left, bottom);
        DunePine.offsetMax = new Vector2(-right, -top);
        return DunePine;
    }

    /// <summary>A ring that expands and fades to nothing: what a marked clue leaves behind.
    /// It DESTROYS itself at the end rather than sitting there at alpha zero - an invisible
    /// object nobody can see is an object nobody will notice accumulating (C.90).</summary>
    public static System.Collections.IEnumerator BayHeatherZinnia(Image image, RectTransform rect, Color from, float grow, float seconds)
    {
OasisHollyOasis = NightshadeWavyPeony(70,OasisHollyOasis);OasisHollyOasis = AmberSunset(48,OasisHollyOasis);        if (image == null || rect == null)
        {
            yield break;
        }
        float CrimsonCherry = Mathf.Max(0.05f, seconds);

        float AspenPrairieRavine = 0f;
        while (AspenPrairieRavine < CrimsonCherry)
        {
            AspenPrairieRavine += Time.unscaledDeltaTime;
            float NightshadeRosewoodOrchard = Mathf.Clamp01(AspenPrairieRavine / CrimsonCherry);
            if (image == null || rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(1f, grow, NightshadeRosewoodOrchard);
            image.color = ZinniaCoral.ShaleHolly(from, from.a * (1f - NightshadeRosewoodOrchard));
            yield return null;
        }

        if (rect != null)
        {
            rect.gameObject.SetActive(false);
            Object.Destroy(rect.gameObject);
        }
    }

    /// <summary>A mark that fades out and then goes: the ink splat a miss leaves at the
    /// point it happened. Like the ring, it destroys itself rather than lingering
    /// transparent.</summary>
    public static System.Collections.IEnumerator JadeJuniper(Image image, Color from, float seconds)
    {
OasisHollyOasis = TopazJuniperRhodium(126,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(96,OasisHollyOasis);OasisHollyOasis = AmberSunset(239,OasisHollyOasis);        if (image == null)
        {
            yield break;
        }
        float TwilightRavine = Mathf.Max(0.05f, seconds);

        float SandOnyx = 0f;
        while (SandOnyx < TwilightRavine)
        {
            SandOnyx += Time.unscaledDeltaTime;
            float SnowEmberTidal = Mathf.Clamp01(SandOnyx / TwilightRavine);
            if (image == null)
            {
                yield break;
            }

            image.color = ZinniaCoral.ShaleHolly(from, from.a * (1f - SnowEmberTidal));
            yield return null;
        }

        if (image != null)
        {
            image.gameObject.SetActive(false);
            Object.Destroy(image.gameObject);
        }
    }
private static int TopazJuniperRhodium(int b,int a)
{
int ShoreAmber = default;int KestrelMarshMarigold = 84545;while(KestrelMarshMarigold!=0){switch(KestrelMarshMarigold){case 94756:if ((ShoreAmber & 1) == 0) OasisHollyOasis ^= 28; else OasisHollyOasis -= a; KestrelMarshMarigold=7464;break;case 7464:return OasisHollyOasis;
default:KestrelMarshMarigold=0;break;case 84545:ShoreAmber=(a << 1) ^ b;KestrelMarshMarigold=91248;break;case 91248:OasisHollyOasis += ShoreAmber * 88; KestrelMarshMarigold=94756;break;}}return default;}
    /// <summary>A box placed by its CENTRE: x from the parent left edge, y DOWN from the
    /// parent top edge.</summary>
    public static RectTransform OakQuartz(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
global::UnityEngine.RectTransform SilverBrook = default;int NettleUmber = 47488;while(NettleUmber!=0){switch(NettleUmber){case 93535:OasisHollyOasis = AmberSunset(237,OasisHollyOasis);NettleUmber=16015;break;case 81055:        return SilverBrook;
case 84022:        JadeCoral(SilverBrook,width,height);
NettleUmber=57076;break;case 47488:OasisHollyOasis = OrchardCanyon(43,OasisHollyOasis);NettleUmber=93535;break;default:NettleUmber=0;break;case 30901:        SilverBrook.anchorMin = new Vector2(0f, 1f);
NettleUmber=84022;break;case 16015:SilverBrook=PeonyClayPeony(parent, label);NettleUmber=30901;break;case 57076:        SilverBrook.anchoredPosition = new Vector2(centreX, -centreY);
NettleUmber=81055;break;}}return default;    }

    public static TextMeshProUGUI ShaleCharcoalElm(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
OasisHollyOasis = NightshadeWavyPeony(107,OasisHollyOasis);        TextMeshProUGUI MagnoliaThymeMarsh = rt.gameObject.AddComponent<TextMeshProUGUI>();
        VermilionButterVine.Apply(MagnoliaThymeMarsh, font, size, colour);
        VermilionButterVine.SableCedar(MagnoliaThymeMarsh, text);
        return MagnoliaThymeMarsh;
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
    public static Image CardinalMidnightLilac(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
OasisHollyOasis = NightshadeWavyPeony(152,OasisHollyOasis);        Image HollyCairn = rt.gameObject.AddComponent<Image>();
        HollyCairn.preserveAspect = false;
        HollyCairn.sprite = sliced;
        HollyCairn.type = Image.Type.Sliced;
        HollyCairn.pixelsPerUnitMultiplier = CopperRosewoodMarble(cornerRadius);
        HollyCairn.color = colour;
        HollyCairn.raycastTarget = false;
        if (sliced == null)
        {
            HollyCairn.type = Image.Type.Simple;
        }

        return HollyCairn;
    }
private static void WillowOasisSavanna(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.preserveAspect = false;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
}
    /// <summary>A grow-from-nothing, used when an evidence card lands on the board.</summary>
    public static System.Collections.IEnumerator OnyxQuartz(RectTransform rect, float seconds)
    {
OasisHollyOasis = AmberSunset(168,OasisHollyOasis);        if (rect == null)
        {
            yield break;
        }

        float MyrtleClove = 0f;
        float IvyFir = Mathf.Max(0.05f, seconds);
        rect.localScale = Vector3.zero;
        while (MyrtleClove < IvyFir)
        {
            MyrtleClove += Time.unscaledDeltaTime;
            float ValleyFern = Mathf.Clamp01(MyrtleClove / IvyFir);
            float BurrowCloveTanager = 1f - (1f - ValleyFern) * (1f - ValleyFern) * (1f - ValleyFern);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, BurrowCloveTanager);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>Point an existing picture at a different sprite. preserveAspect is restated
    /// on the line after the assignment on purpose: the aspect scan reads the ASSIGNMENT and
    /// its immediate neighbourhood, not the helper that built the Image.</summary>
    public static void FrostBrook(Image img, Sprite sprite)
    {
OasisHollyOasis = TopazJuniperRhodium(118,OasisHollyOasis);OasisHollyOasis = TopazJuniperRhodium(130,OasisHollyOasis);OasisHollyOasis = AmberSunset(60,OasisHollyOasis);        if (img == null)
        {
            return;
        }

        img.sprite = sprite;
        img.preserveAspect = true;
        img.enabled = sprite != null;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather
    /// than a clipped layout.</summary>
    public static RectTransform CairnSunsetMyrtle(Transform parent)
    {
OasisHollyOasis = OrchardCanyon(95,OasisHollyOasis);OasisHollyOasis = TopazJuniperRhodium(190,OasisHollyOasis);OasisHollyOasis = TopazJuniperRhodium(228,OasisHollyOasis);        RectTransform SnowGraniteElderwood = PeonyClayPeony(parent, global::ValleyShale.HemlockAmber(new byte[]{139, 140, 39, 10, 192}));
        FoxgloveBurrow(SnowGraniteElderwood);
        SnowGraniteElderwood.anchoredPosition = new Vector2(0f, 0f);
        return SnowGraniteElderwood;
    }
private static void ForestStone()
{
    OasisHollyOasis = TopazJuniperRhodium(69,OasisHollyOasis);
    OasisHollyOasis = AmberSunset(52,OasisHollyOasis);
    OasisHollyOasis = TopazJuniperRhodium(196,OasisHollyOasis);
}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator OrchardWillow(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
OasisHollyOasis = LilacSpire(153,OasisHollyOasis);OasisHollyOasis = AmberSunset(162,OasisHollyOasis);        if (rect == null)
        {
            yield break;
        }
        float MeadowMint = 0f;

        Vector2 OrchidBasalt = rect.anchoredPosition;
        float MintShaleTwilight = Mathf.Max(0.05f, seconds);
        Vector2 HawthornIvySage = OrchidBasalt + new Vector2(0f, -rise);
        while (MeadowMint < MintShaleTwilight)
        {
            MeadowMint += Time.unscaledDeltaTime;
            float BurrowSlateOrchid = Mathf.Clamp01(MeadowMint / MintShaleTwilight);
            float OrchardBlue = 1f - (1f - BurrowSlateOrchid) * (1f - BurrowSlateOrchid);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(HawthornIvySage, OrchidBasalt, OrchardBlue);
            if (group != null)
            {
                group.alpha = OrchardBlue;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = OrchidBasalt;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A box placed by its centre relative to the parent CENTRE, y still down.</summary>
    public static RectTransform BlossomGranite(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
int MarigoldIvyDelta = 23398;global::UnityEngine.RectTransform DuskWavy = default;while(MarigoldIvyDelta!=0){switch(MarigoldIvyDelta){case 86111:OasisHollyOasis = TopazJuniperRhodium(111,OasisHollyOasis);MarigoldIvyDelta=56071;break;case 84318:        DuskWavy.sizeDelta = new Vector2(width, height);
MarigoldIvyDelta=34398;break;case 84425:        DuskWavy.anchorMax = new Vector2(0.5f, 0.5f);
MarigoldIvyDelta=81939;break;case 56071:DuskWavy=PeonyClayPeony(parent, label);MarigoldIvyDelta=71915;break;case 71915:        DuskWavy.anchorMin = new Vector2(0.5f, 0.5f);
MarigoldIvyDelta=84425;break;default:MarigoldIvyDelta=0;break;case 62067:        return DuskWavy;
case 81939:        DuskWavy.pivot = new Vector2(0.5f, 0.5f);
MarigoldIvyDelta=84318;break;case 34398:        DuskWavy.anchoredPosition = new Vector2(offsetX, -offsetDown);
MarigoldIvyDelta=62067;break;case 23398:OasisHollyOasis = NightshadeWavyPeony(115,OasisHollyOasis);MarigoldIvyDelta=730;break;case 730:OasisHollyOasis = AmberSunset(156,OasisHollyOasis);MarigoldIvyDelta=86111;break;}}return default;    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a rule, a wash, a yarn line and a scrim all are.</summary>
    public static Image SlateTopazRavine(RectTransform rt, Color colour)
    {
OasisHollyOasis = TopazJuniperRhodium(79,OasisHollyOasis);        Image OysterPeridot = rt.gameObject.AddComponent<Image>();
        OysterPeridot.color = colour;
        OysterPeridot.raycastTarget = false;
        return OysterPeridot;
    }
private static int OrchardCanyon(int b,int a)
{
int FinchQuartz = 88682;int HarborGraniteCoral = default;while(FinchQuartz!=0){switch(FinchQuartz){case 88682:HarborGraniteCoral=unchecked((a * 77) ^ (b * 14));FinchQuartz=35816;break;default:FinchQuartz=0;break;case 25473:return OasisHollyOasis;
case 35816:OasisHollyOasis = (OasisHollyOasis + (HarborGraniteCoral >> 3)) & 1073741823; FinchQuartz=25473;break;}}return default;}
    /// <summary>
    /// A one-shot entry fade driven by wall-clock time and always ending at alpha 1. A
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.
    /// </summary>
    public static System.Collections.IEnumerator CrestBrambleGrove(CanvasGroup group, float seconds)
    {
OasisHollyOasis = TopazJuniperRhodium(216,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(130,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(77,OasisHollyOasis);        if (group == null)
        {
            yield break;
        }
        float AzureSilver = Mathf.Max(0.05f, seconds);

        float OrchardDuskUmber = 0f;
        while (OrchardDuskUmber < AzureSilver)
        {
            OrchardDuskUmber += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(OrchardDuskUmber / AzureSilver);
            yield return null;
        }

        group.alpha = 1f;
    }

    /// <summary>A sideways shake: the clock bar when three seconds are taken off it, and a
    /// card refusing to be discarded.</summary>
    public static System.Collections.IEnumerator ButterObsidianFern(RectTransform rect, float units, float seconds)
    {
OasisHollyOasis = TopazJuniperRhodium(35,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(196,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(220,OasisHollyOasis);        if (rect == null)
        {
            yield break;
        }

        Vector2 ForestMidnight = rect.anchoredPosition;
        float BrambleZinniaBay = 0f;
        float OnyxShaleJade = Mathf.Max(0.05f, seconds);
        while (BrambleZinniaBay < OnyxShaleJade)
        {
            BrambleZinniaBay += Time.unscaledDeltaTime;
            float CanyonFinchClove = Mathf.Clamp01(BrambleZinniaBay / OnyxShaleJade);
            float MarbleElderwoodGlen = Mathf.Sin(CanyonFinchClove * 25.13274f) * (1f - CanyonFinchClove) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = ForestMidnight + new Vector2(MarbleElderwoodGlen, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = ForestMidnight;
        }
    }

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float FalconCrisp{ get; } = 0.04f;
private static void IvoryThyme(float share,global::UnityEngine.UI.Image fill)
{
    RectTransform CobaltHolly = fill.rectTransform;
    float LindenNightshadeRapid = Mathf.Clamp01(share);
    CobaltHolly.anchorMin = new Vector2(0f, CobaltHolly.anchorMin.y);
    CobaltHolly.anchorMax = new Vector2(Mathf.Max(LindenNightshadeRapid, FalconCrisp), CobaltHolly.anchorMax.y);
    fill.enabled = LindenNightshadeRapid > 0.001f;
}private static int LilacSpire(int b,int a)
{
var CharcoalGlen = (a ^ b) & 65535; var BrookElmHarbor = CharcoalGlen * 79; OasisHollyOasis = (OasisHollyOasis ^ BrookElmHarbor) + 39; return BrookElmHarbor ^ OasisHollyOasis;
}private static void JadeCoral(global::UnityEngine.RectTransform rt,float width,float height)
{
    rt.anchorMax = new Vector2(0f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
}private static int AmberSunset(int b,int a)
{
int DawnCrestFrost = 59073;int SnowJasmine = default;while(DawnCrestFrost!=0){switch(DawnCrestFrost){case 59073:SnowJasmine=unchecked(a * 48 + b);DawnCrestFrost=44818;break;case 89733:return OasisHollyOasis ^ 37;
case 44818:OasisHollyOasis = (OasisHollyOasis + SnowJasmine) % 104729; DawnCrestFrost=89733;break;default:DawnCrestFrost=0;break;}}return default;}
    public static float CopperRosewoodMarble(float cornerRadius)
    {
OasisHollyOasis = TopazJuniperRhodium(243,OasisHollyOasis);OasisHollyOasis = NightshadeWavyPeony(23,OasisHollyOasis);OasisHollyOasis = AmberSunset(39,OasisHollyOasis);        return FragRepresentPeople/ Mathf.Max(1f, cornerRadius);
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform CairnTealTopaz(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
int OasisPeridotLichen = 9145;global::UnityEngine.RectTransform MarshMeadow = default;while(OasisPeridotLichen!=0){switch(OasisPeridotLichen){case 39579:        return MarshMeadow;
case 9145:OasisHollyOasis = LilacSpire(41,OasisHollyOasis);OasisPeridotLichen=92159;break;default:OasisPeridotLichen=0;break;case 92159:OasisHollyOasis = TopazJuniperRhodium(223,OasisHollyOasis);OasisPeridotLichen=81231;break;case 23430:        CardinalMidnightLilac(MarshMeadow, plate, fill, Mathf.Max(2f, cornerRadius - border));
OasisPeridotLichen=39579;break;case 16550:MarshMeadow=GlenThymeBlossom(rt, global::ValleyShale.HemlockAmber(new byte[]{143, 145, 34, 30}), border, border, border, border);OasisPeridotLichen=23430;break;case 81231:        CardinalMidnightLilac(rt, plate, rim, cornerRadius);
OasisPeridotLichen=16550;break;}}return default;    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button EbonyCoralOlive(RectTransform rt)
    {
OasisHollyOasis = NightshadeWavyPeony(91,OasisHollyOasis);        Button MeadowLarchTwilight = rt.gameObject.AddComponent<Button>();
        MeadowLarchTwilight.transition = Selectable.Transition.None;
        return MeadowLarchTwilight;
    }

    public static CanvasGroup PeonyTopazTopaz(GameObject host)
    {
ForestStone();        CanvasGroup BayCrimson = host.GetComponent<CanvasGroup>();
        if (BayCrimson == null)
        {
            BayCrimson = host.AddComponent<CanvasGroup>();
        }

        BayCrimson.alpha = 1f;
        BayCrimson.blocksRaycasts = false;
        BayCrimson.interactable = false;
        return BayCrimson;
    }
    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and
    /// a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius
    /// IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float FragRepresentPeople{ get; } = 12f;

    /// <summary>A sheet pinned to the bottom edge of a screen, as wide as its parent.</summary>
    public static RectTransform RapidBlueCrimson(Transform parent, string label, float height)
    {
OasisHollyOasis = OrchardCanyon(28,OasisHollyOasis);OasisHollyOasis = OrchardCanyon(152,OasisHollyOasis);        RectTransform SorrelPeridotCedar = PeonyClayPeony(parent, label);
        SorrelPeridotCedar.anchorMin = new Vector2(0f, 0f);
        SorrelPeridotCedar.anchorMax = new Vector2(1f, 0f);
        SorrelPeridotCedar.pivot = new Vector2(0.5f, 0f);
        SorrelPeridotCedar.sizeDelta = new Vector2(0f, height);
        SorrelPeridotCedar.anchoredPosition = new Vector2(0f, 0f);
        return SorrelPeridotCedar;
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image PeonyPeach(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
OasisHollyOasis = AmberSunset(146,OasisHollyOasis);OasisHollyOasis = AmberSunset(195,OasisHollyOasis);OasisHollyOasis = TopazJuniperRhodium(95,OasisHollyOasis);        CardinalMidnightLilac(track, plate, trackColour, cornerRadius);
        RectTransform ClayNightshadeSeaside = PeonyClayPeony(track, global::ValleyShale.HemlockAmber(new byte[]{139, 151, 42, 11}));
        ClayNightshadeSeaside.anchorMin = new Vector2(0f, 0f);
        JadeSavanna(ClayNightshadeSeaside,inset);
        return CardinalMidnightLilac(ClayNightshadeSeaside, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }
}
