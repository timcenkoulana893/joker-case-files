using UnityEngine;

/// <summary>
/// What a closed case is worth, and what it opens.
///
/// The score is a sum of terms the result card can show one per line, multiplied by the
/// chain bonus - so a player who reads the breakdown can see exactly where the number came
/// from. Nothing here is a hidden curve.
///
/// Assisted work counts at HALF and caps the rank at B. That is what makes the idle
/// backstop an accessibility floor rather than the fast path: a player who waits it out
/// closes the case, and closes it worse than a player who looked.
/// </summary>
public static class JcRank
{
    public static int RankNone { get; } = 0;

    public static int RankC { get; } = 1;

    public static int RankB { get; } = 2;

    public static int RankA { get; } = 3;

    public static int RankS { get; } = 4;

    public static string Letter(int rank)
    {
        if (rank == RankS)
        {
            return "S";
        }

        if (rank == RankA)
        {
            return "A";
        }

        if (rank == RankB)
        {
            return "B";
        }

        if (rank == RankC)
        {
            return "C";
        }

        return "-";
    }

    /// <summary>The multiplier a streak is worth: one step per unbroken correct action,
    /// stopped at the ceiling so a long case cannot run away with the score.</summary>
    public static float Multiplier(int bestStreak)
    {
        return Mathf.Min(JcConfig.StreakCeiling, 1f + JcConfig.StreakStep * bestStreak);
    }

    /// <summary>The sum before the multiplier. Assisted actions are counted at half their
    /// term, which is why they are passed in separately rather than folded into the
    /// counts.</summary>
    public static int Base(int clues, int links, int binned, int clockLeft, int suspicion, int assisted)
    {
        int gross = clues * JcConfig.ScoreClue
                  + links * JcConfig.ScoreLink
                  + binned * JcConfig.ScoreBinned
                  + clockLeft * JcConfig.ScoreClockUnit
                  - suspicion * JcConfig.ScoreSuspicion;
        int rebate = assisted * JcConfig.ScoreClue / 2;
        return Mathf.Max(0, gross - rebate);
    }

    public static int Score(int clues, int links, int binned, int clockLeft, int suspicion,
                            int assisted, int bestStreak)
    {
        float scaled = Base(clues, links, binned, clockLeft, suspicion, assisted) * Multiplier(bestStreak);
        return Mathf.Max(0, Mathf.FloorToInt(scaled));
    }

    /// <summary>
    /// The rank a closed case earns. A case the clock took is no rank at all, and nothing
    /// is unlocked by it: the file simply stays open.
    ///
    /// Two caps apply before the score is even read. A case worked with the backstop's help
    /// cannot rank above B, and a case worked with every suspicion pip filled cannot rank
    /// above C - so the two ways of getting through a room without reading it are both
    /// worth less than reading it.
    /// </summary>
    public static int Of(bool solved, int score, int assisted, int suspicion)
    {
        if (!solved)
        {
            return RankNone;
        }

        int rank = RankC;
        if (score >= JcConfig.RankSScore)
        {
            rank = RankS;
        }
        else if (score >= JcConfig.RankAScore)
        {
            rank = RankA;
        }
        else if (score >= JcConfig.RankBScore)
        {
            rank = RankB;
        }

        if (assisted > 0 && rank > RankB)
        {
            rank = RankB;
        }

        if (suspicion >= JcConfig.SuspicionMax && rank > RankC)
        {
            rank = RankC;
        }

        return rank;
    }

    /// <summary>Whether this rank earns the case's artefact for the vault.</summary>
    public static bool EarnsArtefact(int rank)
    {
        return rank >= RankA;
    }

    /// <summary>Whether this rank earns the case's dossier page.</summary>
    public static bool EarnsPage(int rank)
    {
        return rank >= RankB;
    }

    /// <summary>The line the result card and the win card both print, so the two can never
    /// claim different unlocks for the same case.</summary>
    public static string UnlockLine(int caseIndex, int rank)
    {
        if (EarnsArtefact(rank))
        {
            return "VAULT: " + JcCases.Artefact(caseIndex) + " UNLOCKED";
        }

        if (EarnsPage(rank))
        {
            return "VAULT: " + JcCases.Page(caseIndex) + " FILED";
        }

        if (rank == RankC)
        {
            return "NO NEW ARTEFACT - REACH RANK B";
        }

        return "THE FILE STAYS OPEN";
    }
}
