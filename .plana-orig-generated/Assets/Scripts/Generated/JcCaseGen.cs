using UnityEngine;

/// <summary>
/// Builds one case from a seed, and refuses to hand back a case it cannot prove is
/// workable.
///
/// A random layout can legitimately come out unusable - two marks on top of each other, a
/// plant wearing a tag the chain also needs, a par time the clock cannot cover - so every
/// candidate is checked against five assertions and regenerated up to twenty times. Only
/// when twenty candidates in a row fail is the hand-written FALLBACK used, and the headless
/// sweep reports how often that happens so "it never fires" is a measurement rather than a
/// hope.
///
/// Nothing here touches Unity beyond Vector2, so the whole rules layer can be replayed
/// offline against the shipped code.
/// </summary>
public static class JcCaseGen
{
    /// <summary>How many candidates are tried before the hand-written layout is used.</summary>
    public static int MaxAttempts { get; } = 20;

    /// <summary>The closest two mark centres may ever be. The grid plus the jitter ceiling
    /// cannot produce less than 160 units, so this is an assertion rather than a
    /// constraint - but a changed jitter would break the nearest-mark test silently, and
    /// this is where that would be caught.</summary>
    public static float MinMarkSeparation { get; } = 155f;

    /// <summary>Seconds of margin the clock must have over the par time of a careful run,
    /// so a case is never only just possible.</summary>
    public static float ParMargin { get; } = 60f;

    private static float ParLook { get; } = 2.4f;

    private static float ParLink { get; } = 1.8f;

    private static float ParBin { get; } = 1.5f;

    public static JcLayout Build(int caseIndex, int attempt)
    {
        int seed = JcRng.SeedFor(caseIndex, attempt);
        JcRng rng = new JcRng().InitWithSeed(seed);
        for (int i = 0; i < MaxAttempts; i++)
        {
            JcLayout candidate = Draw(caseIndex, attempt, seed, rng, false);
            if (IsWorkable(candidate))
            {
                return candidate;
            }
        }

        return Fallback(caseIndex, attempt, seed);
    }

    /// <summary>One candidate. Cells come from a shuffled index list, so they are distinct
    /// by construction; the chain is five distinct tags in a random order and the plants are
    /// drawn from the three the chain did NOT take, so reading the legend is what tells a
    /// plant from a clue.</summary>
    private static JcLayout Draw(int caseIndex, int attempt, int seed, JcRng rng, bool flat)
    {
        int plants = JcCases.PlantCount(caseIndex);
        int marks = JcCases.CluesPerCase + plants;

        int[] cellPool = Series(JcConfig.SweepCells);
        rng.Shuffle(cellPool);

        int[] tagPool = Series(JcTags.Count);
        rng.Shuffle(tagPool);

        int[] chain = new int[JcCases.CluesPerCase];
        for (int i = 0; i < chain.Length; i++)
        {
            chain[i] = tagPool[i];
        }

        // Which slot each mark takes is shuffled too, so the plants are not always the last
        // marks in the room and a player cannot learn to sweep in a fixed order.
        int[] slots = Series(marks);
        rng.Shuffle(slots);

        int[] cells = new int[marks];
        bool[] plantFlags = new bool[marks];
        int[] tags = new int[marks];
        float[] jitterX = new float[marks];
        float[] jitterY = new float[marks];

        for (int i = 0; i < marks; i++)
        {
            cells[i] = cellPool[i];
            jitterX[i] = flat ? 0f : rng.Signed();
            jitterY[i] = flat ? 0f : rng.Signed();
        }

        for (int i = 0; i < marks; i++)
        {
            int slot = slots[i];
            bool plant = i >= JcCases.CluesPerCase;
            plantFlags[slot] = plant;
            tags[slot] = plant ? tagPool[JcCases.CluesPerCase + (i - JcCases.CluesPerCase)] : chain[i];
        }

        JcLayout layout = new JcLayout().Init(caseIndex, attempt, seed, false,
            cells, plantFlags, tags, jitterX, jitterY, chain);
        return Dress(layout, rng);
    }

    /// <summary>
    /// The furniture of the room: nine silhouettes in a generated arrangement, and the ORDER
    /// in which the lamp finds them. Two of them stand in the light from the first frame and
    /// each clue found lights one more, so the room clears as the case does.
    ///
    /// It carries no gameplay, and that is the point twice over: it is what makes two
    /// attempts at the same case look like two different evenings, and it is what makes one
    /// sweep tap a visibly different screen from the one before it.
    /// </summary>
    private static JcLayout Dress(JcLayout layout, JcRng rng)
    {
        int count = layout.PropCount;
        int[] kind = new int[count];
        int[] rank = new int[count];
        float[] px = new float[count];
        float[] py = new float[count];
        float[] pw = new float[count];
        float[] ph = new float[count];

        int[] litPool = Series(count);
        rng.Shuffle(litPool);
        for (int i = 0; i < count; i++)
        {
            rank[litPool[i]] = i;
        }

        for (int i = 0; i < count; i++)
        {
            kind[i] = rng.Next(4);
            float column = (i % 3) + 0.5f;
            float row = (i / 3) + 0.5f;
            px[i] = column / 3f + (rng.Unit() - 0.5f) * 0.14f;
            py[i] = row / 3f + (rng.Unit() - 0.5f) * 0.12f;
            pw[i] = 0.16f + rng.Unit() * 0.16f;
            ph[i] = 0.08f + rng.Unit() * 0.18f;
        }

        float lampX = 0.25f + rng.Unit() * 0.5f;
        float lampY = 0.18f + rng.Unit() * 0.5f;
        float lampSize = 0.55f + rng.Unit() * 0.35f;
        return layout.WithDressing(kind, rank, px, py, pw, ph, lampX, lampY, lampSize);
    }

    /// <summary>
    /// The five assertions a case has to pass before a player is ever shown it.
    /// </summary>
    public static bool IsWorkable(JcLayout layout)
    {
        if (layout == null)
        {
            return false;
        }

        return DistinctCells(layout)
            && MarksInsideField(layout)
            && MarksApart(layout)
            && ChainIsSound(layout)
            && ParFitsTheClock(layout);
    }

    /// <summary>1. No two marks share a cell, and the counts are what the case asked for.</summary>
    private static bool DistinctCells(JcLayout layout)
    {
        int expected = JcCases.CluesPerCase + JcCases.PlantCount(layout.CaseIndex);
        if (layout.MarkCount != expected || layout.PlantCount != expected - JcCases.CluesPerCase)
        {
            return false;
        }

        for (int i = 0; i < layout.MarkCount; i++)
        {
            if (layout.MarkCell[i] < 0 || layout.MarkCell[i] >= JcConfig.SweepCells)
            {
                return false;
            }

            for (int j = i + 1; j < layout.MarkCount; j++)
            {
                if (layout.MarkCell[i] == layout.MarkCell[j])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>2. Every mark is drawn fully inside the playfield after its jitter, so none
    /// of them is half under the frame.</summary>
    private static bool MarksInsideField(JcLayout layout)
    {
        float half = JcConfig.MarkerSize * 0.5f;
        float left = JcLayout.InnerLeft;
        float right = left + JcConfig.InnerWidth;
        float top = JcLayout.InnerTop;
        float bottom = top + JcConfig.InnerHeight;
        for (int i = 0; i < layout.MarkCount; i++)
        {
            Vector2 centre = layout.MarkCentre(i);
            if (centre.x - half < left || centre.x + half > right)
            {
                return false;
            }

            if (centre.y - half < top || centre.y + half > bottom)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>3. No two mark centres are closer than the separation floor, so the
    /// nearest-mark test that resolves a tap is never ambiguous.</summary>
    private static bool MarksApart(JcLayout layout)
    {
        for (int i = 0; i < layout.MarkCount; i++)
        {
            for (int j = i + 1; j < layout.MarkCount; j++)
            {
                if (Vector2.Distance(layout.MarkCentre(i), layout.MarkCentre(j)) < MinMarkSeparation)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>4. The chain is five distinct tags, each one carried by exactly one real
    /// clue, and no plant wears a tag the chain needs.</summary>
    private static bool ChainIsSound(JcLayout layout)
    {
        if (layout.Chain == null || layout.Chain.Length != JcCases.CluesPerCase)
        {
            return false;
        }

        for (int i = 0; i < layout.Chain.Length; i++)
        {
            for (int j = i + 1; j < layout.Chain.Length; j++)
            {
                if (layout.Chain[i] == layout.Chain[j])
                {
                    return false;
                }
            }
        }

        for (int i = 0; i < layout.Chain.Length; i++)
        {
            int carriers = 0;
            for (int m = 0; m < layout.MarkCount; m++)
            {
                if (!layout.MarkPlant[m] && layout.MarkTag[m] == layout.Chain[i])
                {
                    carriers = carriers + 1;
                }
            }

            if (carriers != 1)
            {
                return false;
            }
        }

        for (int m = 0; m < layout.MarkCount; m++)
        {
            if (layout.MarkPlant[m] && layout.ChainPlace(layout.MarkTag[m]) >= 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>5. A careful run fits inside the clock with real margin, so the case is
    /// never only just possible.</summary>
    private static bool ParFitsTheClock(JcLayout layout)
    {
        return ParSeconds(layout) + ParMargin <= JcCases.Clock(layout.CaseIndex);
    }

    /// <summary>What a run costs a player who does nothing wrong: looking at five marks,
    /// stringing four links, discarding the plants.</summary>
    public static float ParSeconds(JcLayout layout)
    {
        return JcCases.CluesPerCase * ParLook
             + JcCases.LinksPerCase * ParLink
             + layout.PlantCount * ParBin;
    }

    /// <summary>
    /// The hand-written layout, used only when twenty candidates in a row failed. It is a
    /// guarantee that the player always gets a workable case, never the case the game is
    /// meant to be: it has no jitter and a chain in tag order, which is exactly what makes
    /// it recognisable in a bug report.
    /// </summary>
    public static JcLayout Fallback(int caseIndex, int attempt, int seed)
    {
        int plants = JcCases.PlantCount(caseIndex);
        int marks = JcCases.CluesPerCase + plants;
        int[] cells = new int[marks];
        bool[] plantFlags = new bool[marks];
        int[] tags = new int[marks];
        float[] jitterX = new float[marks];
        float[] jitterY = new float[marks];
        int[] chain = new int[JcCases.CluesPerCase];

        for (int i = 0; i < JcCases.CluesPerCase; i++)
        {
            chain[i] = i;
        }

        for (int i = 0; i < marks; i++)
        {
            cells[i] = (i * 2) % JcConfig.SweepCells;
            bool plant = i >= JcCases.CluesPerCase;
            plantFlags[i] = plant;
            tags[i] = plant ? JcCases.CluesPerCase + (i - JcCases.CluesPerCase) : i;
            jitterX[i] = 0f;
            jitterY[i] = 0f;
        }

        JcLayout layout = new JcLayout().Init(caseIndex, attempt, seed, true,
            cells, plantFlags, tags, jitterX, jitterY, chain);
        JcRng rng = new JcRng().InitWithSeed(seed);
        return Dress(layout, rng);
    }

    private static int[] Series(int count)
    {
        int[] values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = i;
        }

        return values;
    }
}
