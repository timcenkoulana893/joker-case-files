using UnityEngine.UI;
using UnityEngine;
using TMPro;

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
public sealed class SisterGlow
{

    /// <summary>The ink splat a miss leaves at the point it happened.</summary>
    public Image MakeSplat(Vector2 framePoint)
    {
int VioletEmeraldDaisy = 7406;float CanyonWavy = default;float BlueEvergreenCoral = default;global::DotInputCounter CharcoalStoneHickory = default;global::UnityEngine.RectTransform RavineShoreShore = default;while(VioletEmeraldDaisy!=0){switch(VioletEmeraldDaisy){case 38624:RavineShoreShore=LuteHammer.At(this.AshLotus, global::BraveReserve.DcxP(new byte[]{158, 142, 42, 6, 209}), CanyonWavy, BlueEvergreenCoral, 150f, 150f);VioletEmeraldDaisy=4579;break;default:VioletEmeraldDaisy=0;break;case 7406:LichenOpal = ThornDuneUmber(182,LichenOpal);VioletEmeraldDaisy=66505;break;case 83908:CanyonWavy=framePoint.x - LeechResistance.OutcomeJustice;VioletEmeraldDaisy=60408;break;case 66505:CharcoalStoneHickory=DotInputCounter.GenderCellarPanther;VioletEmeraldDaisy=83908;break;case 4579:        return LuteHammer.Plate(RavineShoreShore, CharcoalStoneHickory == null ? null : CharcoalStoneHickory.OnlyTeach, MistakePowerup.WithAlpha(MistakePowerup.ChargeHolly, 0.6f), 75f);
case 60408:BlueEvergreenCoral=framePoint.y - LeechResistance.VolumeHighlineVan;VioletEmeraldDaisy=38624;break;}}return default;    }

    /// <summary>Light the CELL the lens points at, not the mark in it: the lens narrows the
    /// search, it does not answer it.</summary>
    public void ShowLens(int mark)
    {
LichenOpal = DuneTeal(207,LichenOpal);LichenOpal = ValeRiverLime(173,LichenOpal);LichenOpal = IvorySage(239,LichenOpal);        if (this.SeasideRidge == null || mark < 0)
        {
            return;
        }

        Vector2 CobaltKestrelPine = LeechResistance.CellCentre(this.DuskOysterMoss.BlackholeHereScabbard.LinkCodex[mark]);
        this.SeasideRidge.anchoredPosition = new Vector2(CobaltKestrelPine.x - LeechResistance.OutcomeJustice, -(CobaltKestrelPine.y - LeechResistance.VolumeHighlineVan));
        this.SeasideRidge.gameObject.SetActive(true);
    }
private static int ValeRiverLime(int b,int a)
{
var ElderwoodSnowLavender = a + b + 43; LichenOpal = (LichenOpal ^ ElderwoodSnowLavender) + 31; return LichenOpal & 2147483647;
}    private Image BeechSkyNightshade;
    private Image[] DuneSunsetButter;
private static int ThornDuneUmber(int b,int a)
{
int OakPalm = 70068;int CobaltCanyon = default;while(OakPalm!=0){switch(OakPalm){default:OakPalm=0;break;case 70068:CobaltCanyon=a ^ b ^ 18;OakPalm=24530;break;case 39140:return CobaltCanyon;
case 24530:for (var ThymeMidnightCoral = 1; ThymeMidnightCoral <= 3; ThymeMidnightCoral++) CobaltCanyon += (CobaltCanyon % (ThymeMidnightCoral + 24)) ^ LichenOpal; OakPalm=27020;break;case 27020:LichenOpal = CobaltCanyon; OakPalm=39140;break;}}return default;}
    private float PropRadius(float height,int kind)
    {
LichenOpal = JadeDuneGale(47,LichenOpal);LichenOpal = ValeRiverLime(123,LichenOpal);LichenOpal = SlateQuillNimbus(110,LichenOpal);        if (kind == 1)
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
    private Image[] TealDawnOak;

    /// <summary>A slow shimmer over the untaken marks, so the room is alive without being a
    /// light show. It is driven by the view's own clock rather than by a loop of its own, so
    /// it stops dead the moment the panel is switched off.</summary>
    public void Shimmer(float clock)
    {
LichenOpal = SlateQuillNimbus(36,LichenOpal);LichenOpal = ThornDuneUmber(120,LichenOpal);        if (EndgameStupid.PenSuccessSpeak)
        {
            return;
        }

        float NettleSpringCrest = 0.4f + 0.18f * Mathf.Sin(clock * 2.6f);
        for (int AshLaurel = 0; AshLaurel < this.DuneSunsetButter.Length; AshLaurel++)
        {
            if (this.DuneSunsetButter[AshLaurel] == null || this.DuskOysterMoss.IsTaken(AshLaurel))
            {
                continue;
            }

            this.DuneSunsetButter[AshLaurel].color = MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, NettleSpringCrest);
        }
    }
private static int LichenOpal;    private RectTransform AshLotus;

    public void SetVisible(bool visible)
    {
int HavenGraniteGarnet = 15117;while(HavenGraniteGarnet!=0){switch(HavenGraniteGarnet){default:HavenGraniteGarnet=0;break;case 73119:
        this.SpruceGlade.gameObject.SetActive(visible);
HavenGraniteGarnet=0;break;case 15117:LichenOpal = JadeDuneGale(56,LichenOpal);HavenGraniteGarnet=46824;break;case 46824:LichenOpal = JadeDuneGale(176,LichenOpal);HavenGraniteGarnet=30746;break;case 23210:        if (this.SpruceGlade == null || this.SpruceGlade.gameObject.activeSelf == visible)
        {
            return;
        }
HavenGraniteGarnet=73119;break;case 30746:LichenOpal = SlateQuillNimbus(204,LichenOpal);HavenGraniteGarnet=23210;break;}}    }

    public RectTransform MarkRect(int mark)
    {
LichenOpal = JadeDuneGale(165,LichenOpal);LichenOpal = SlateQuillNimbus(8,LichenOpal);LichenOpal = SlateQuillNimbus(45,LichenOpal);        if (this.SpireForest == null || mark < 0 || mark >= this.SpireForest.Length)
        {
            return null;
        }

        return this.SpireForest[mark];
    }
    private RectTransform SeasideRidge;
    private ShovelStarchContext DuskOysterMoss;
private static int SlateQuillNimbus(int b,int a)
{
int PeridotJuniper = default;int ShaleLagoonEbony = 7514;int LilacSorrelCoal = default;while(ShaleLagoonEbony!=0){switch(ShaleLagoonEbony){case 7514:PeridotJuniper=(a ^ b) & 65535;ShaleLagoonEbony=56377;break;case 78676:return LilacSorrelCoal ^ LichenOpal;
default:ShaleLagoonEbony=0;break;case 56377:LilacSorrelCoal=PeridotJuniper * 16;ShaleLagoonEbony=61520;break;case 61520:LichenOpal = (LichenOpal ^ LilacSorrelCoal) + 39; ShaleLagoonEbony=78676;break;}}return default;}
    /// <summary>The wash over the room with no clue in hand, and with every clue in hand.
    /// The difference is what makes one sweep frame plainly a different screen from the
    /// one before it.</summary>
    private static float WormholeNothingScaler{ get; } = 0.62f;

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
LichenOpal = IvorySage(232,LichenOpal);LichenOpal = SlateQuillNimbus(89,LichenOpal);        int FernMarigoldWavy = this.DuskOysterMoss.AtticJumpdrive;
        if (this.BeechSkyNightshade != null)
        {
            float CypressRosewoodBreeze = Mathf.Clamp01((float)FernMarigoldWavy / FractureBicycleGarment.MastPinnacleRock);
            this.BeechSkyNightshade.color = MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, Mathf.Lerp(WormholeNothingScaler, BogYokeHeath, CypressRosewoodBreeze));
        }

        if (this.TealDawnOak == null)
        {
            return;
        }

        LeechResistance BlossomLaurel = this.DuskOysterMoss.BlackholeHereScabbard;
        for (int ShaleUmber = 0; ShaleUmber < this.TealDawnOak.Length; ShaleUmber++)
        {
            if (this.TealDawnOak[ShaleUmber] == null)
            {
                continue;
            }

            this.TealDawnOak[ShaleUmber].color = BlossomLaurel.PropLit(ShaleUmber, FernMarigoldWavy)
                ? MistakePowerup.WithAlpha(MistakePowerup.SpikeBazaarDeclare, 0.95f)
                : MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.88f);
        }
    }

    /// <summary>Convert a screen point into the frame coordinates the layout places marks
    /// in. The room rect is exactly the inner rect of the playfield, so its local space is
    /// canvas units and the conversion is two additions.</summary>
    public Vector2 Framepoint(Vector2 screenPoint, Camera camera)
    {
LichenOpal = ThornDuneUmber(11,LichenOpal);LichenOpal = IvorySage(109,LichenOpal);        Vector2 LarchGarnetPrairie;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.SpruceGlade, screenPoint, camera, out LarchGarnetPrairie);
        float ForestHeather = ManageBlindTarget.JamElk* 0.5f - LarchGarnetPrairie.y + LeechResistance.VolumeHighlineVan;
        float ThicketAzure = LarchGarnetPrairie.x + ManageBlindTarget.AnvilMiningMagpie* 0.5f + LeechResistance.OutcomeJustice;
        return new Vector2(ThicketAzure, ForestHeather);
    }
    private RectTransform[] SpireForest;

    /// <summary>A mark's centre in the room's own local space: the layout works in frame
    /// coordinates, and the room is the inner rect of the playfield within that frame.</summary>
    private Vector2 LocalCentre(int mark)
    {
LichenOpal = JadeDuneGale(184,LichenOpal);LichenOpal = ValeRiverLime(240,LichenOpal);LichenOpal = ValeRiverLime(55,LichenOpal);        Vector2 MintSlate = this.DuskOysterMoss.BlackholeHereScabbard.MarkCentre(mark);
        return new Vector2(MintSlate.x - LeechResistance.OutcomeJustice, MintSlate.y - LeechResistance.VolumeHighlineVan);
    }
private static int JadeDuneGale(int b,int a)
{
var TopazHemlockHeather = a & 1023; var FoxgloveDewBramble = b & 1023; var FernNightshade = (TopazHemlockHeather * 30) ^ (FoxgloveDewBramble * 37); LichenOpal += FernNightshade >> 2; return LichenOpal ^ FernNightshade;
}
    public void HideLens()
    {
LichenOpal = JadeDuneGale(71,LichenOpal);LichenOpal = SlateQuillNimbus(91,LichenOpal);LichenOpal = SlateQuillNimbus(108,LichenOpal);        if (this.SeasideRidge == null)
        {
            return;
        }

        this.SeasideRidge.gameObject.SetActive(false);
    }

    /// <summary>
    /// Build the room inside the playfield. The order is deliberate and is the draw order:
    /// the picture, the wash that keeps a gold mark legible over it, the lamp pool, the
    /// furniture, then the marks - so nothing opaque is ever created after the thing it
    /// would cover (C.13).
    /// </summary>
    public SisterGlow Build(RectTransform parent, ShovelStarchContext round, System.Action onTap)
    {
LichenOpal = JadeDuneGale(43,LichenOpal);LichenOpal = IvorySage(69,LichenOpal);        DotInputCounter CopperTanagerVermilion = DotInputCounter.GenderCellarPanther;
        this.DuskOysterMoss = round;
        this.SpruceGlade = LuteHammer.Stretch(parent, global::BraveReserve.DcxP(new byte[]{158, 137, 35, 2, 213, 166, 175, 218, 184, 100}), 0f, 0f, 0f, 0f);

        RectTransform TundraOasisRavine = LuteHammer.Stretch(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{159, 145, 41, 10, 228, 152, 186}), 0f, 0f, 0f, 0f);
        LuteHammer.Backdrop(TundraOasisRavine, CopperTanagerVermilion == null ? null : CopperTanagerVermilion.TodayNeedleStorm, Color.white);

        RectTransform BirchMint = LuteHammer.Stretch(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{159, 145, 41, 10, 242, 139, 189, 203}), 0f, 0f, 0f, 0f);
        this.BeechSkyNightshade = LuteHammer.Fill(BirchMint, MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, WormholeNothingScaler));

        {float FoxgloveAspenCedar = default;int TopazMallowMagnolia = 54864;global::UnityEngine.RectTransform GlenAspen = default;global::DotInputCounter JayCherryBreeze = default;global::LeechResistance WavySorrel = default;while(TopazMallowMagnolia!=0){switch(TopazMallowMagnolia){case 97405:JayCherryBreeze=DotInputCounter.GenderCellarPanther;TopazMallowMagnolia=29078;break;case 45929:WavySorrel=this.DuskOysterMoss.BlackholeHereScabbard;TopazMallowMagnolia=97405;break;case 20655:GlenAspen=LuteHammer.At(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{129, 159, 43, 23, 245, 133, 161, 207}),
            WavySorrel.ProperProductThose* ManageBlindTarget.AnvilMiningMagpie, WavySorrel.SwampAverageEmpty* ManageBlindTarget.JamElk, FoxgloveAspenCedar, FoxgloveAspenCedar);TopazMallowMagnolia=11566;break;case 29078:FoxgloveAspenCedar=ManageBlindTarget.AnvilMiningMagpie* WavySorrel.RoundPortcullis;TopazMallowMagnolia=20655;break;case 54864:LichenOpal = JadeDuneGale(164,LichenOpal);TopazMallowMagnolia=23834;break;default:TopazMallowMagnolia=0;break;case 11566:        LuteHammer.Plate(GlenAspen, JayCherryBreeze == null ? null : JayCherryBreeze.OnlyTeach, MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.13f), FoxgloveAspenCedar * 0.5f);
TopazMallowMagnolia=0;break;case 91258:LichenOpal = JadeDuneGale(41,LichenOpal);TopazMallowMagnolia=45929;break;case 23834:LichenOpal = IvorySage(3,LichenOpal);TopazMallowMagnolia=91258;break;}}}
        {global::DotInputCounter DeltaFoxglove = default;int SorrelSableSnow = 86430;global::LeechResistance CardinalCoalSable = default;global::UnityEngine.RectTransform OliveThymeClay = default;while(SorrelSableSnow!=0){switch(SorrelSableSnow){case 54470:OliveThymeClay=LuteHammer.Stretch(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{157, 140, 41, 23, 214}), 0f, 0f, 0f, 0f);SorrelSableSnow=20395;break;case 54292:        for (int EvergreenCrimsonOlive = 0; EvergreenCrimsonOlive < CardinalCoalSable.ExploreCompensationDome; EvergreenCrimsonOlive++)
        {
            float AzureEbonyCherry = CardinalCoalSable.PropH(EvergreenCrimsonOlive) * ManageBlindTarget.JamElk;
            float PrairieSunsetTeal = CardinalCoalSable.PropW(EvergreenCrimsonOlive) * ManageBlindTarget.AnvilMiningMagpie;
            RectTransform ThymeOnyxJuniper = LuteHammer.At(OliveThymeClay, global::BraveReserve.DcxP(new byte[]{157, 140, 41, 23}) + EvergreenCrimsonOlive.ToString(),
                CardinalCoalSable.PropX(EvergreenCrimsonOlive) * ManageBlindTarget.AnvilMiningMagpie, CardinalCoalSable.PropY(EvergreenCrimsonOlive) * ManageBlindTarget.JamElk, PrairieSunsetTeal, AzureEbonyCherry);
            this.TealDawnOak[EvergreenCrimsonOlive] = LuteHammer.Plate(ThymeOnyxJuniper, DeltaFoxglove == null ? null : DeltaFoxglove.OnlyTeach,
                MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.88f), this.PropRadius(AzureEbonyCherry,CardinalCoalSable.PropKind(EvergreenCrimsonOlive)));
            LuteHammer.TopRule(ThymeOnyxJuniper, MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.22f), 3f);
        }
SorrelSableSnow=0;break;case 93304:DeltaFoxglove=DotInputCounter.GenderCellarPanther;SorrelSableSnow=54470;break;default:SorrelSableSnow=0;break;case 20395:        this.TealDawnOak = new Image[CardinalCoalSable.ExploreCompensationDome];
SorrelSableSnow=54292;break;case 86430:LichenOpal = IvorySage(165,LichenOpal);SorrelSableSnow=69859;break;case 69859:CardinalCoalSable=this.DuskOysterMoss.BlackholeHereScabbard;SorrelSableSnow=93304;break;}}}

        this.SeasideRidge = LuteHammer.At(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{129, 155, 40, 20, 230, 143, 162, 207}), 0f, 0f, ManageBlindTarget.StepAmmo, ManageBlindTarget.RogueParagonBattlement);
        this.HarborSilver = LuteHammer.Plate(this.SeasideRidge, CopperTanagerVermilion == null ? null : CopperTanagerVermilion.OnlyTeach,
            MistakePowerup.WithAlpha(MistakePowerup.CousinTubeVital, 0.42f), 26f);
        this.SeasideRidge.gameObject.SetActive(false);

        this.CairnGladeElm = LuteHammer.Stretch(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{128, 159, 52, 12, 214}), 0f, 0f, 0f, 0f);
        this.AshLotus = LuteHammer.Stretch(this.SpruceGlade, global::BraveReserve.DcxP(new byte[]{136, 152, 32, 2, 198, 158, 189}), 0f, 0f, 0f, 0f);
        {int ButterButter = default;int NightshadeCoalClover = 19616;float StoneIris = default;global::DotInputCounter NettleGlade = default;global::LeechResistance DuskValley = default;while(NightshadeCoalClover!=0){switch(NightshadeCoalClover){case 93314:        this.DuneSunsetButter = new Image[ButterButter];
NightshadeCoalClover=23961;break;case 19616:LichenOpal = JadeDuneGale(19,LichenOpal);NightshadeCoalClover=93135;break;case 17465:ButterButter=DuskValley.ArcaneSpeed;NightshadeCoalClover=93314;break;default:NightshadeCoalClover=0;break;case 23961:        this.WavyBellPeach = new Image[ButterButter];
NightshadeCoalClover=65599;break;case 93135:DuskValley=this.DuskOysterMoss.BlackholeHereScabbard;NightshadeCoalClover=8879;break;case 59536:
        for (int SeasideOpalBoulder = 0; SeasideOpalBoulder < ButterButter; SeasideOpalBoulder++)
        {
            Vector2 TanagerThicket = this.LocalCentre(SeasideOpalBoulder);
            RectTransform MyrtleCoalMagnolia = LuteHammer.At(this.CairnGladeElm, global::BraveReserve.DcxP(new byte[]{128, 159, 52, 12}) + SeasideOpalBoulder.ToString(), TanagerThicket.x, TanagerThicket.y, StoneIris, StoneIris);
            this.SpireForest[SeasideOpalBoulder] = MyrtleCoalMagnolia;

            // The halo is only drawn in high contrast, where a mark has to read as a solid
            // ring rather than as a shape to be found. It is created before the glyph so it
            // sits behind it.
            this.WavyBellPeach[SeasideOpalBoulder] = LuteHammer.Plate(MyrtleCoalMagnolia, NettleGlade == null ? null : NettleGlade.OnlyTeach,
                MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.72f), StoneIris * 0.5f);

            RectTransform AspenTealOpal = LuteHammer.At(MyrtleCoalMagnolia, global::BraveReserve.DcxP(new byte[]{138, 146, 63, 23, 205}), StoneIris * 0.5f, StoneIris * 0.5f,
                ManageBlindTarget.ShirtThink, ManageBlindTarget.ShirtThink);

            // Every mark wears the SAME silhouette, plant or not: the room is not allowed
            // to give the answer away, only the corkboard is.
            this.DuneSunsetButter[SeasideOpalBoulder] = LuteHammer.Picture(AspenTealOpal, NettleGlade == null ? null : NettleGlade.KnuckleVortexHeaven, MistakePowerup.MonarchNear);
        }
NightshadeCoalClover=51400;break;case 8879:NettleGlade=DotInputCounter.GenderCellarPanther;NightshadeCoalClover=17465;break;case 65599:        this.SpireForest = new RectTransform[ButterButter];
NightshadeCoalClover=31148;break;case 51400:
        this.PaintMarks();
NightshadeCoalClover=0;break;case 31148:StoneIris=ManageBlindTarget.ShirtThink* DebrisSigil;NightshadeCoalClover=59536;break;}}}
        this.PaintRoom();

        // The room answers taps as one control. It is registered LAST so it sits newest in
        // the router, and it is the only thing in the sweep that is registered at all.
        DriftwoodZinc.HitArea(this.SpruceGlade, 0, onTap);
        return this;
    }

    /// <summary>
    /// Repaint every mark. Low alpha by default, because looking is the game; a solid ring
    /// with a dark halo when HIGH CONTRAST MARKERS is on, because finding a clue should not
    /// depend on picking a faint shape out of a dark room.
    /// </summary>
    public void PaintMarks()
    {
LichenOpal = DuneTeal(176,LichenOpal);LichenOpal = ValeRiverLime(174,LichenOpal);        bool GarnetHickory = EndgameStupid.PenSuccessSpeak;
        for (int PeridotOrchardSavanna = 0; PeridotOrchardSavanna < this.DuneSunsetButter.Length; PeridotOrchardSavanna++)
        {
            bool ButterAzureTundra = this.DuskOysterMoss.IsTaken(PeridotOrchardSavanna);
            if (this.WavyBellPeach[PeridotOrchardSavanna] != null)
            {
                this.WavyBellPeach[PeridotOrchardSavanna].enabled = GarnetHickory && !ButterAzureTundra;
            }

            if (this.DuneSunsetButter[PeridotOrchardSavanna] == null)
            {
                continue;
            }

            if (ButterAzureTundra)
            {
                this.DuneSunsetButter[PeridotOrchardSavanna].color = MistakePowerup.WithAlpha(MistakePowerup.RagdollBardLedge, 0.25f);
                continue;
            }

            this.DuneSunsetButter[PeridotOrchardSavanna].color = MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, GarnetHickory ? 0.85f : 0.4f);
        }
    }

    public Image RingImage(RectTransform ring)
    {
int HarborFlaxCairn = 69326;while(HarborFlaxCairn!=0){switch(HarborFlaxCairn){case 69326:LichenOpal = JadeDuneGale(161,LichenOpal);HarborFlaxCairn=52795;break;case 70850:        return ring == null ? null : ring.GetComponent<Image>();
case 52795:LichenOpal = ThornDuneUmber(79,LichenOpal);HarborFlaxCairn=70850;break;default:HarborFlaxCairn=0;break;}}return default;    }
    private static float DebrisSigil{ get; } = 1.55f;
private static int IvorySage(int b,int a)
{
var UmberEvergreen = (b ^ 38) | 1; var CedarTrellisDune = (a ^ 6) + 1; LichenOpal = LichenOpal ^ (CedarTrellisDune * UmberEvergreen % 100003); return LichenOpal + CedarTrellisDune;
}private static int DuneTeal(int b,int a)
{
var TopazZinniaFir = a; switch ((a ^ b ^ 53) & 3) { default: LichenOpal -= TopazZinniaFir | 53; break; case 1: LichenOpal ^= TopazZinniaFir * 18; break; case 0: LichenOpal += TopazZinniaFir + 18; break; } return LichenOpal ^ TopazZinniaFir;
}    private Image[] WavyBellPeach;
    private Image HarborSilver;
    private RectTransform CairnGladeElm;

    private static float BogYokeHeath{ get; } = 0.26f;

    /// <summary>The gold ring a marked clue leaves behind, started by the game view so the
    /// coroutine lives on a MonoBehaviour that will stop it when the panel closes.</summary>
    public RectTransform MakeRing(int mark)
    {
LichenOpal = IvorySage(246,LichenOpal);LichenOpal = SlateQuillNimbus(142,LichenOpal);LichenOpal = JadeDuneGale(5,LichenOpal);        Vector2 DawnCopperViolet = this.LocalCentre(mark);
        float HawthornCrimsonMallow = ManageBlindTarget.ShirtThink* 1.2f;
        DotInputCounter IvoryBreezePalm = DotInputCounter.GenderCellarPanther;
        RectTransform IrisAutumn = LuteHammer.At(this.AshLotus, global::BraveReserve.DcxP(new byte[]{159, 151, 40, 0}), DawnCopperViolet.x, DawnCopperViolet.y, HawthornCrimsonMallow, HawthornCrimsonMallow);
        LuteHammer.Plate(IrisAutumn, IvoryBreezePalm == null ? null : IvoryBreezePalm.OnlyTeach, MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.75f), HawthornCrimsonMallow * 0.5f);
        return IrisAutumn;
    }

    private RectTransform SpruceGlade;

    /// <summary>The violet sweep pulses while the reveal lasts, so a screenshot taken during
    /// it shows a cell plainly being searched.</summary>
    public void TickLens(float clock)
    {
float LaurelWavyBirch = default;int ShoreLilacIvory = 6843;while(ShoreLilacIvory!=0){switch(ShoreLilacIvory){case 6843:LichenOpal = IvorySage(180,LichenOpal);ShoreLilacIvory=43946;break;case 43946:        if (this.HarborSilver == null || this.SeasideRidge == null || !this.SeasideRidge.gameObject.activeSelf)
        {
            return;
        }
ShoreLilacIvory=59404;break;case 59404:LaurelWavyBirch=0.28f + 0.22f * Mathf.Sin(clock * 6f);ShoreLilacIvory=59828;break;default:ShoreLilacIvory=0;break;case 59828:        this.HarborSilver.color = MistakePowerup.WithAlpha(MistakePowerup.CousinTubeVital, LaurelWavyBirch);
ShoreLilacIvory=0;break;}}    }

    public RectTransform MileSilenceRule    {
        get { LichenOpal = IvorySage(111,LichenOpal);return this.SpruceGlade; }
    }
}
