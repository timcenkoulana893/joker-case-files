using UnityEngine;

/// <summary>
/// Everything the dossier remembers between sessions, behind one small door: which files
/// are open, the best score and rank on each, the running clue count, the fastest close,
/// the best chain, what the vault holds and the three play settings.
///
/// It is written only from here, never from a view, so there is exactly one place that
/// knows what a key is called and what a sane default is. Nothing leaves the device: this
/// is PlayerPrefs and nothing else - no network, no account, no purchase. Case points are a
/// score, not a currency; they are counted, never spent, and cannot be bought.
///
/// A best score and a best rank only ever RISE. A careless replay can cost the player the
/// seconds it took, never the record they already set.
/// </summary>
public static class JcStore
{
    private static string KeyUnlocked { get; } = "jcf.unlocked";

    private static string KeyBest { get; } = "jcf.best.";

    private static string KeyRank { get; } = "jcf.rank.";

    private static string KeyClues { get; } = "jcf.clues";

    private static string KeySolved { get; } = "jcf.solved";

    private static string KeyFastest { get; } = "jcf.fastest";

    private static string KeyChain { get; } = "jcf.chain";

    private static string KeyArtefacts { get; } = "jcf.art";

    private static string KeyPages { get; } = "jcf.page";

    private static string KeyContrast { get; } = "jcf_contrast";

    private static string KeyBigTap { get; } = "jcf_bigtap";

    private static string KeySnap { get; } = "jcf_snap";

    /// <summary>The highest case index the inspector may open. Case one is always open.</summary>
    public static int Unlocked
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyUnlocked, 0), 0, JcCases.Count - 1); }
    }

    public static bool IsUnlocked(int index)
    {
        return index <= Unlocked;
    }

    public static int BestScore(int index)
    {
        return PlayerPrefs.GetInt(KeyBest + index.ToString(), 0);
    }

    public static int BestRank(int index)
    {
        return PlayerPrefs.GetInt(KeyRank + index.ToString(), JcRank.RankNone);
    }

    public static bool IsSolved(int index)
    {
        return BestRank(index) > JcRank.RankNone;
    }

    /// <summary>Every clue ever marked, which is the figure the hub chip carries.</summary>
    public static int Clues
    {
        get { return PlayerPrefs.GetInt(KeyClues, 0); }
    }

    public static int Solved
    {
        get { return PlayerPrefs.GetInt(KeySolved, 0); }
    }

    /// <summary>Seconds of the quickest close, or zero when no case has been closed.</summary>
    public static int Fastest
    {
        get { return PlayerPrefs.GetInt(KeyFastest, 0); }
    }

    /// <summary>The best chain multiplier, stored as hundredths so the whole dossier stays
    /// integer and cannot drift between sessions.</summary>
    public static float BestChain
    {
        get { return PlayerPrefs.GetInt(KeyChain, 100) / 100f; }
    }

    public static bool HasArtefact(int index)
    {
        return (PlayerPrefs.GetInt(KeyArtefacts, 0) & (1 << index)) != 0;
    }

    public static bool HasPage(int index)
    {
        return (PlayerPrefs.GetInt(KeyPages, 0) & (1 << index)) != 0;
    }

    public static int VaultCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < JcCases.Count; i++)
            {
                if (HasArtefact(i))
                {
                    count = count + 1;
                }

                if (HasPage(i))
                {
                    count = count + 1;
                }
            }

            return count;
        }
    }

    public static int VaultTotal
    {
        get { return JcCases.Count * 2; }
    }

    // -- settings -----------------------------------------------------------

    /// <summary>When on, a mark is drawn as a solid ring with a dark halo instead of a
    /// low-alpha shimmer, so finding one does not depend on picking a faint shape out of a
    /// dark room.</summary>
    public static bool HighContrast
    {
        get { return PlayerPrefs.GetInt(KeyContrast, 0) != 0; }
    }

    /// <summary>When on, the radius a tap counts within grows, and the tray cards with it.</summary>
    public static bool LargeTargets
    {
        get { return PlayerPrefs.GetInt(KeyBigTap, 0) != 0; }
    }

    /// <summary>When on, a drag that ends near a pin connects to it; when off the drop has
    /// to land on the card itself.</summary>
    public static bool LinkAssist
    {
        get { return PlayerPrefs.GetInt(KeySnap, 1) != 0; }
    }

    /// <summary>The radius a sweep tap counts within, which is the one number the LARGE TAP
    /// TARGETS switch moves.</summary>
    public static float TapRadius
    {
        get { return LargeTargets ? JcConfig.TapRadiusLarge : JcConfig.TapRadius; }
    }

    /// <summary>The radius a drop snaps within, which is zero - an exact drop - while LINK
    /// ASSIST is off.</summary>
    public static float SnapRadius
    {
        get { return LinkAssist ? JcConfig.SnapRadius : 0f; }
    }

    public static void SetHighContrast(bool on)
    {
        PlayerPrefs.SetInt(KeyContrast, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetLargeTargets(bool on)
    {
        PlayerPrefs.SetInt(KeyBigTap, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetLinkAssist(bool on)
    {
        PlayerPrefs.SetInt(KeySnap, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    // -- the ledger ---------------------------------------------------------

    /// <summary>Clues are banked the moment the sweep ends, win or lose: the inspector
    /// found them, and the room cannot take that back.</summary>
    public static void BankClues(int clues)
    {
        if (clues <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(KeyClues, Clues + clues);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Close the books on a case. Everything here only ever improves, and the next file is
    /// opened by any solve at all - rank decides what the vault gains, never whether the
    /// inspector may carry on.
    /// </summary>
    public static void RecordCase(int index, int rank, int score, int secondsTaken, float chain)
    {
        if (rank <= JcRank.RankNone)
        {
            return;
        }

        if (score > BestScore(index))
        {
            PlayerPrefs.SetInt(KeyBest + index.ToString(), score);
        }

        if (rank > BestRank(index))
        {
            PlayerPrefs.SetInt(KeyRank + index.ToString(), rank);
        }

        PlayerPrefs.SetInt(KeySolved, CountSolved());
        if (index + 1 < JcCases.Count && index + 1 > Unlocked)
        {
            PlayerPrefs.SetInt(KeyUnlocked, index + 1);
        }

        if (secondsTaken > 0 && (Fastest == 0 || secondsTaken < Fastest))
        {
            PlayerPrefs.SetInt(KeyFastest, secondsTaken);
        }

        int hundredths = Mathf.RoundToInt(chain * 100f);
        if (hundredths > PlayerPrefs.GetInt(KeyChain, 100))
        {
            PlayerPrefs.SetInt(KeyChain, hundredths);
        }

        GrantVault(index, rank);
        PlayerPrefs.Save();
    }

    private static void GrantVault(int index, int rank)
    {
        if (JcRank.EarnsPage(rank))
        {
            PlayerPrefs.SetInt(KeyPages, PlayerPrefs.GetInt(KeyPages, 0) | (1 << index));
        }

        if (JcRank.EarnsArtefact(rank))
        {
            PlayerPrefs.SetInt(KeyArtefacts, PlayerPrefs.GetInt(KeyArtefacts, 0) | (1 << index));
        }
    }

    /// <summary>Counted from the ranks rather than kept as its own total, so the two can
    /// never disagree about how many files are closed.</summary>
    private static int CountSolved()
    {
        int count = 0;
        for (int i = 0; i < JcCases.Count; i++)
        {
            if (BestRank(i) > JcRank.RankNone)
            {
                count = count + 1;
            }
        }

        return count;
    }

    /// <summary>The next file worth opening: the first one not yet closed, or the last one
    /// when every file is. It is what PLAY on the hub means.</summary>
    public static int NextCase
    {
        get
        {
            for (int i = 0; i <= Unlocked; i++)
            {
                if (!IsSolved(i))
                {
                    return i;
                }
            }

            return Unlocked;
        }
    }

    /// <summary>Clear the ledger. The three play settings are deliberately left alone: a
    /// player asking to start the dossier again is not asking to have their controls
    /// reset.</summary>
    public static void ResetDossier()
    {
        PlayerPrefs.SetInt(KeyUnlocked, 0);
        PlayerPrefs.SetInt(KeyClues, 0);
        PlayerPrefs.SetInt(KeySolved, 0);
        PlayerPrefs.SetInt(KeyFastest, 0);
        PlayerPrefs.SetInt(KeyChain, 100);
        PlayerPrefs.SetInt(KeyArtefacts, 0);
        PlayerPrefs.SetInt(KeyPages, 0);
        for (int i = 0; i < JcCases.Count; i++)
        {
            PlayerPrefs.SetInt(KeyBest + i.ToString(), 0);
            PlayerPrefs.SetInt(KeyRank + i.ToString(), JcRank.RankNone);
        }

        PlayerPrefs.Save();
    }
}
