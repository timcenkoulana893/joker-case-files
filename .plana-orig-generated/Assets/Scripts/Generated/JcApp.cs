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
public sealed class JcApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private GameObject _casesPanel;
    [SerializeField] private GameObject _vaultPanel;
    [SerializeField] private GameObject _dossierPanel;
    [SerializeField] private GameObject _optionsPanel;
    [SerializeField] private GameObject _howToPanel;

    public static JcApp Instance { get; private set; }

    /// <summary>The file the game panel opens when it is next shown.</summary>
    public int PendingCase { get; private set; }

    /// <summary>Raised every time a case is opened, so two attempts at one file are two
    /// different rooms rather than the same picture twice.</summary>
    public int Attempt { get; private set; }

    public bool HasResult { get; private set; }

    public int LastCase { get; private set; }

    public int LastRank { get; private set; }

    public int LastScore { get; private set; }

    public int LastClues { get; private set; }

    public int LastLinks { get; private set; }

    public int LastBinned { get; private set; }

    public int LastClockLeft { get; private set; }

    public int LastSuspicion { get; private set; }

    public int LastAssisted { get; private set; }

    public float LastChain { get; private set; }

    public bool LastSolved { get; private set; }

    /// <summary>The chain the last case asked for, kept so the result card can show the
    /// deduction the player was working toward.</summary>
    public int[] LastChainTags { get; private set; }

    /// <summary>Which chain links were really strung, so the recap can ring the one that
    /// was never made.</summary>
    public bool[] LastChainLinks { get; private set; }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
        this.PendingCase = JcStore.NextCase;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenCases()
    {
        this.SetPanel(this._casesPanel);
    }

    public void OpenVault()
    {
        this.SetPanel(this._vaultPanel);
    }

    public void OpenDossier()
    {
        this.SetPanel(this._dossierPanel);
    }

    public void OpenOptions()
    {
        this.SetPanel(this._optionsPanel);
    }

    public void OpenHowTo()
    {
        this.SetPanel(this._howToPanel);
    }

    public void OpenResult()
    {
        this.SetPanel(this._resultPanel);
    }

    /// <summary>
    /// Open a case. The game panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that, SOLVE AGAIN, the one key every finishing player reaches, would be dead.
    /// </summary>
    public void OpenCase(int caseIndex)
    {
        this.PendingCase = JcCases.Clamp(caseIndex);
        this.Attempt = this.Attempt + 1;
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    /// <summary>Open whichever file the dossier says is next - what PLAY means.</summary>
    public void PlayNext()
    {
        this.OpenCase(JcStore.NextCase);
    }

    /// <summary>Close the books on a case before the result card is raised, so the card is
    /// right on the very first frame it is drawn.</summary>
    public void RecordCase(JcRound round)
    {
        if (round == null)
        {
            return;
        }

        int rank = round.Rank;
        this.HasResult = true;
        this.LastCase = round.Layout.CaseIndex;
        this.LastRank = rank;
        this.LastScore = round.Score;
        this.LastClues = round.CluesFound;
        this.LastLinks = round.LinksMade;
        this.LastBinned = round.BinnedCount;
        this.LastClockLeft = round.Clock.WholeLeft;
        this.LastSuspicion = round.Suspicion;
        this.LastAssisted = round.Assisted;
        this.LastChain = round.Multiplier;
        this.LastSolved = round.Outcome == JcRound.Won;
        this.LastChainTags = round.Layout.Chain;
        this.StoreChainLinks(round);
        JcStore.BankClues(round.CluesFound);
        int taken = Mathf.Max(0, Mathf.RoundToInt(round.Clock.Start) - round.Clock.WholeLeft);
        JcStore.RecordCase(this.LastCase, rank, this.LastScore, taken, this.LastChain);
    }

    private void StoreChainLinks(JcRound round)
    {
        bool[] links = new bool[JcCases.LinksPerCase];
        for (int i = 0; i < links.Length; i++)
        {
            links[i] = round.IsLinked(i);
        }

        this.LastChainLinks = links;
    }

    private void HideAll()
    {
        this.SetPanel(null);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._resultPanel, target);
        this.Toggle(this._casesPanel, target);
        this.Toggle(this._vaultPanel, target);
        this.Toggle(this._dossierPanel, target);
        this.Toggle(this._optionsPanel, target);
        this.Toggle(this._howToPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the splash never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
