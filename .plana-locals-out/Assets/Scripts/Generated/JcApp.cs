using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive a single panel - which file to open
/// next, and how the last one closed - because the result card has to be correct on the
/// very first frame anyone sees of it, which means it must be filled before it is shown.
/// </summary>
public sealed class CuriousRemedyInvite : MonoBehaviour
{

    public int ParasolShieldFast{ get; private set; }

    public void OpenVault()
    {
NightshadeCoalSand = LumenSlate(109,NightshadeCoalSand);NightshadeCoalSand = PineMaple(151,NightshadeCoalSand);NightshadeCoalSand = GlenPine(74,NightshadeCoalSand);        this.SetPanel(this.FrostBasaltFir);
    }
    [SerializeField] private GameObject BarkCoveOrchid;

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the splash never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
int HarborPeony = 27944;while(HarborPeony!=0){switch(HarborPeony){case 81859:        if (!this.BackPressed())
        {
            return;
        }
HarborPeony=15832;break;case 27944:NightshadeCoalSand = VesperTarn(109,NightshadeCoalSand);HarborPeony=81859;break;case 15832:
        this.HandleBack();
HarborPeony=0;break;default:HarborPeony=0;break;}}    }

    public int OutsideClaymoreSeed{ get; private set; }

    public int WarrantRampIndoor{ get; private set; }

    public void OpenSplash()
    {
NightshadeCoalSand = ZephyrLarch(123,NightshadeCoalSand);NightshadeCoalSand = DeltaBirch(197,NightshadeCoalSand);NightshadeCoalSand = MossSageSlate(10,NightshadeCoalSand);        this.SetPanel(this.BarkCoveOrchid);
    }

    private void SetPanel(GameObject target)
    {
NightshadeCoalSand = BriarOakSpire(77,NightshadeCoalSand);NightshadeCoalSand = VesperTarn(219,NightshadeCoalSand);        this.Toggle(target,this.BarkCoveOrchid);
        this.Toggle(target,this.MidnightBreeze);
        this.Toggle(target,this.HickoryMarble);
        this.Toggle(target,this.CherryRhodium);
        this.Toggle(target,this.BreezeCharcoalFir);
        this.Toggle(target,this.FrostBasaltFir);
        this.Toggle(target,this.SilverSilverSable);
        this.Toggle(target,this.ZinniaPeonyRapid);
        this.Toggle(target,this.CharcoalDuneCedar);
    }

    public int BlessedFasttravelWord{ get; private set; }

    public void OpenMenu()
    {
NightshadeCoalSand = MossSageSlate(177,NightshadeCoalSand);NightshadeCoalSand = ZephyrLarch(65,NightshadeCoalSand);        this.SetPanel(this.MidnightBreeze);
    }

    /// <summary>Which chain links were really strung, so the recap can ring the one that
    /// was never made.</summary>
    public bool[] MethaneConjurer{ get; private set; }

    public static CuriousRemedyInvite RescueQuartermaster{ get; private set; }

    /// <summary>Raised every time a case is opened, so two attempts at one file are two
    /// different rooms rather than the same picture twice.</summary>
    public int SenseMood{ get; private set; }

    public void OpenOptions()
    {
NightshadeCoalSand = ZephyrLarch(178,NightshadeCoalSand);NightshadeCoalSand = DeltaBirch(174,NightshadeCoalSand);NightshadeCoalSand = ZephyrLarch(157,NightshadeCoalSand);        this.SetPanel(this.ZinniaPeonyRapid);
    }

    public void OpenResult()
    {
NightshadeCoalSand = LumenSlate(97,NightshadeCoalSand);NightshadeCoalSand = VesperTarn(237,NightshadeCoalSand);NightshadeCoalSand = VesperTarn(69,NightshadeCoalSand);        this.SetPanel(this.CherryRhodium);
    }

    private void HideAll()
    {
NightshadeCoalSand = VesperTarn(99,NightshadeCoalSand);        this.SetPanel(null);
    }
    [SerializeField] private GameObject CherryRhodium;
private static int NightshadeCoalSand;    [SerializeField] private GameObject HickoryMarble;
private static int BriarOakSpire(int b,int a)
{
var PeachLilacUmber = (a + 70) ^ (b - 54); var UmberSeaside = (PeachLilacUmber << 2) ^ (PeachLilacUmber >> 1); NightshadeCoalSand += UmberSeaside & 65535; return NightshadeCoalSand ^ PeachLilacUmber;
}    [SerializeField] private GameObject SilverSilverSable;

    private void Update()
    {
NightshadeCoalSand = GlenPine(92,NightshadeCoalSand);NightshadeCoalSand = PineMaple(60,NightshadeCoalSand);        this.TickBackKey();
    }

    public bool WithoutWelcomeKobold{ get; private set; }

    private void Toggle(GameObject target,GameObject panel)
    {
NightshadeCoalSand = MossSageSlate(125,NightshadeCoalSand);        if (panel == null)
        {
            return;
        }

        bool PineTidalJuniper = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != PineTidalJuniper)
        {
            panel.SetActive(PineTidalJuniper);
        }
    }
    [SerializeField] private GameObject CharcoalDuneCedar;

    private void DropInstance()
    {
int TwilightBlossom = 62899;while(TwilightBlossom!=0){switch(TwilightBlossom){default:TwilightBlossom=0;break;case 89011:NightshadeCoalSand = ZephyrLarch(194,NightshadeCoalSand);TwilightBlossom=52053;break;case 62899:NightshadeCoalSand = LumenSlate(112,NightshadeCoalSand);TwilightBlossom=89011;break;case 52053:        if (ReferenceEquals(RescueQuartermaster, this))
        {
RescueQuartermaster= null;
        }
TwilightBlossom=0;break;}}    }

    /// <summary>
    /// Open a case. The game panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that, SOLVE AGAIN, the one key every finishing player reaches, would be dead.
    /// </summary>
    public void OpenCase(int caseIndex)
    {
NightshadeCoalSand = VesperTarn(74,NightshadeCoalSand);        this.TextBarrel= FractureBicycleGarment.Clamp(caseIndex);
        this.SenseMood= this.SenseMood+ 1;
        this.HideAll();
        this.SetPanel(this.HickoryMarble);
    }
private static int PineMaple(int b,int a)
{
var HickoryEbonyPalm = a ^ (b * 83); for (var ElderwoodWavy = 0; ElderwoodWavy < 3; ElderwoodWavy++) HickoryEbonyPalm = (HickoryEbonyPalm * 35) ^ NightshadeCoalSand; NightshadeCoalSand = HickoryEbonyPalm; return HickoryEbonyPalm;
}private static int VesperTarn(int b,int a)
{
var FinchFrostHoney = a & b & 63; var VermilionAutumn = a | b | 51; NightshadeCoalSand += (VermilionAutumn - FinchFrostHoney) ^ NightshadeCoalSand; return NightshadeCoalSand & 67108863;
}
    public void OpenCases()
    {
NightshadeCoalSand = MossSageSlate(128,NightshadeCoalSand);        this.SetPanel(this.BreezeCharcoalFir);
    }

    public int MemoryFish{ get; private set; }
private static int ZephyrLarch(int b,int a)
{
var RhodiumGlade = a; for (var MidnightThicket = 0; MidnightThicket < 4; MidnightThicket++) { RhodiumGlade = ((RhodiumGlade << 3) | (RhodiumGlade >> 2)) ^ (b + MidnightThicket + 29); } NightshadeCoalSand += RhodiumGlade % 25; return NightshadeCoalSand;
}    [SerializeField] private GameObject ZinniaPeonyRapid;

    /// <summary>Close the books on a case before the result card is raised, so the card is
    /// right on the very first frame it is drawn.</summary>
    public void RecordCase(ShovelStarchContext round)
    {
NightshadeCoalSand = GlenPine(116,NightshadeCoalSand);        if (round == null)
        {
            return;
        }

        int OysterIvory = round.FameWaterSustain;
        this.QualifierDaybreak= true;
        this.BlessedFasttravelWord= round.BlackholeHereScabbard.LumpGang;
        this.JokeAlderSay= OysterIvory;
        this.EmpireSalt= round.SopranoInletVisor;
        this.AstrolabeSpaceAchieve= round.AtticJumpdrive;
        this.OutsideClaymoreSeed= round.LocalTradingpost;
        this.WarrantRampIndoor= round.StrongCabinWyrmling;
        this.InfirmaryIgnite= round.SeedDonkeyMare.SongPatchStranger;
        this.MemoryFish= round.ApricotPromotionFormula;
        this.ParasolShieldFast= round.AisleTranslateBailey;
        this.WakeTwigWreath= round.HurdleExpose;
        this.WithoutWelcomeKobold= round.SuggestTiaraCheetah== ShovelStarchContext.ResinTalent;
        this.ChapelSomehow= round.BlackholeHereScabbard.EmblemPivot;
        {var SummitOrchard = round;NightshadeCoalSand = BriarOakSpire(83,NightshadeCoalSand);NightshadeCoalSand = LumenSlate(219,NightshadeCoalSand);NightshadeCoalSand = LumenSlate(212,NightshadeCoalSand);        bool[] TundraNightshade = new bool[FractureBicycleGarment.GripInsistEnrage];
        for (int CairnOyster = 0; CairnOyster < TundraNightshade.Length; CairnOyster++)
        {
            TundraNightshade[CairnOyster] = SummitOrchard.IsLinked(CairnOyster);
        }

        this.MethaneConjurer= TundraNightshade;
}
        EndgameStupid.BankClues(round.AtticJumpdrive);
        int LilacLagoonCharcoal = Mathf.Max(0, Mathf.RoundToInt(round.SeedDonkeyMare.SurpriseGuildbank) - round.SeedDonkeyMare.SongPatchStranger);
        EndgameStupid.RecordCase(this.BlessedFasttravelWord, OysterIvory, this.EmpireSalt, LilacLagoonCharcoal, this.WakeTwigWreath);
    }

    public int AstrolabeSpaceAchieve{ get; private set; }

    private void OnDisable()
    {
NightshadeCoalSand = DeltaBirch(206,NightshadeCoalSand);NightshadeCoalSand = MossSageSlate(34,NightshadeCoalSand);        this.DropInstance();
    }

    public float WakeTwigWreath{ get; private set; }

    /// <summary>The chain the last case asked for, kept so the result card can show the
    /// deduction the player was working toward.</summary>
    public int[] ChapelSomehow{ get; private set; }

    private bool BackPressed()
    {
NightshadeCoalSand = PineMaple(106,NightshadeCoalSand);NightshadeCoalSand = LumenSlate(138,NightshadeCoalSand);        UnityEngine.InputSystem.Keyboard AzureClove = UnityEngine.InputSystem.Keyboard.current;
        if (AzureClove == null)
        {
            return false;
        }

        return AzureClove.escapeKey.wasPressedThisFrame;
    }
    [SerializeField] private GameObject BreezeCharcoalFir;
private static int LumenSlate(int b,int a)
{
var MintWillow = a ^ (b * 21); for (var TanagerPeridotIris = 0; TanagerPeridotIris < 3; TanagerPeridotIris++) MintWillow = (MintWillow * 28) ^ NightshadeCoalSand; NightshadeCoalSand = MintWillow; return MintWillow;
}
    public int InfirmaryIgnite{ get; private set; }

    public void OpenDossier()
    {
NightshadeCoalSand = MossSageSlate(175,NightshadeCoalSand);        this.SetPanel(this.SilverSilverSable);
    }
    [SerializeField] private GameObject FrostBasaltFir;
private static int MossSageSlate(int b,int a)
{
var NightshadeCoralClove = (a % 17) + (b % 19) + 40; var PeridotFoxgloveDawn = (NightshadeCoralClove * 34) ^ NightshadeCoalSand; NightshadeCoalSand = PeridotFoxgloveDawn + NightshadeCoralClove; return PeridotFoxgloveDawn;
}    [SerializeField] private GameObject MidnightBreeze;

    public int EmpireSalt{ get; private set; }

    public bool QualifierDaybreak{ get; private set; }

    private void HandleBack()
    {
int IvoryDaisy = 45140;while(IvoryDaisy!=0){switch(IvoryDaisy){case 64459:NightshadeCoalSand = MossSageSlate(190,NightshadeCoalSand);IvoryDaisy=99318;break;case 41533:
        if (this.MidnightBreeze != null && this.MidnightBreeze.activeSelf)
        {
            return;
        }
IvoryDaisy=79455;break;case 79455:
        this.OpenMenu();
IvoryDaisy=0;break;case 99318:        if (this.BarkCoveOrchid != null && this.BarkCoveOrchid.activeSelf)
        {
            return;
        }
IvoryDaisy=41533;break;case 45140:NightshadeCoalSand = VesperTarn(26,NightshadeCoalSand);IvoryDaisy=64459;break;default:IvoryDaisy=0;break;}}    }

    /// <summary>Open whichever file the dossier says is next - what PLAY means.</summary>
    public void PlayNext()
    {
int SeasideBeechAutumn = 53703;while(SeasideBeechAutumn!=0){switch(SeasideBeechAutumn){case 14980:NightshadeCoalSand = VesperTarn(210,NightshadeCoalSand);SeasideBeechAutumn=22424;break;case 22753:        this.OpenCase(EndgameStupid.SignMineRice);
SeasideBeechAutumn=0;break;case 53703:NightshadeCoalSand = DeltaBirch(218,NightshadeCoalSand);SeasideBeechAutumn=14980;break;default:SeasideBeechAutumn=0;break;case 22424:NightshadeCoalSand = VesperTarn(99,NightshadeCoalSand);SeasideBeechAutumn=22753;break;}}    }

    public void OpenHowTo()
    {
NightshadeCoalSand = ZephyrLarch(38,NightshadeCoalSand);NightshadeCoalSand = DeltaBirch(162,NightshadeCoalSand);NightshadeCoalSand = BriarOakSpire(171,NightshadeCoalSand);        this.SetPanel(this.CharcoalDuneCedar);
    }

    /// <summary>The file the game panel opens when it is next shown.</summary>
    public int TextBarrel{ get; private set; }

    private void Start()
    {
int LotusVine = 72430;while(LotusVine!=0){switch(LotusVine){case 72430:NightshadeCoalSand = ZephyrLarch(86,NightshadeCoalSand);LotusVine=94860;break;default:LotusVine=0;break;case 94860:        this.OpenSplash();
LotusVine=0;break;}}    }
private static int GlenPine(int b,int a)
{
var EmeraldOasisUmber = b; for (var OakPineTrellis = 0; OakPineTrellis < 5; OakPineTrellis++) EmeraldOasisUmber = (EmeraldOasisUmber + a + 50) ^ (OakPineTrellis * 58); NightshadeCoalSand ^= EmeraldOasisUmber >> 1; return NightshadeCoalSand + (EmeraldOasisUmber & 8191);
}
    public int JokeAlderSay{ get; private set; }

    private void OnEnable()
    {
NightshadeCoalSand = PineMaple(18,NightshadeCoalSand);        {int TealBellAutumn = 54661;while(TealBellAutumn!=0){switch(TealBellAutumn){case 54661:NightshadeCoalSand = MossSageSlate(81,NightshadeCoalSand);TealBellAutumn=99355;break;case 67465:RescueQuartermaster= this;
TealBellAutumn=94433;break;case 94433:        this.TextBarrel= EndgameStupid.SignMineRice;
TealBellAutumn=0;break;case 99355:NightshadeCoalSand = VesperTarn(178,NightshadeCoalSand);TealBellAutumn=67465;break;default:TealBellAutumn=0;break;}}}
    }
private static int DeltaBirch(int b,int a)
{
var BasaltJasmine = (a % 17) + (b % 19) + 16; var HollySky = (BasaltJasmine * 7) ^ NightshadeCoalSand; NightshadeCoalSand = HollySky + BasaltJasmine; return HollySky;
}}
