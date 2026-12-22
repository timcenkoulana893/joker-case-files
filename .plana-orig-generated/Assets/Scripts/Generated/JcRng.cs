/// <summary>
/// The one random stream of the game: a local System.Random, seeded from the case being
/// opened, never the engine global.
///
/// A seed derived from the case and the attempt makes every layout reproducible from two
/// integers, which is what turns a report of a bad case into something that can be
/// replayed. It also guarantees the thing the player actually notices: the second attempt
/// at a case is a different room from the first, because the attempt counter has moved.
/// </summary>
public sealed class JcRng
{
    private System.Random _source;

    private int _seed;

    public int Seed
    {
        get { return this._seed; }
    }

    /// <summary>Two large primes keep neighbouring (case, attempt) pairs far apart in the
    /// stream, so attempt two of a case does not open on a near-copy of attempt one.</summary>
    public static int SeedFor(int caseIndex, int attempt)
    {
        return (caseIndex * 7919) ^ (attempt * 104729);
    }

    public JcRng Init(int caseIndex, int attempt)
    {
        this._seed = SeedFor(caseIndex, attempt);
        this._source = new System.Random(this._seed);
        return this;
    }

    public JcRng InitWithSeed(int seed)
    {
        this._seed = seed;
        this._source = new System.Random(seed);
        return this;
    }

    /// <summary>A value in [0, bound).</summary>
    public int Next(int bound)
    {
        if (bound <= 1)
        {
            return 0;
        }

        return this._source.Next(bound);
    }

    /// <summary>A value in [-1, 1], used for the jitter that keeps the sweep grid from
    /// being readable off the screen after two cases.</summary>
    public float Signed()
    {
        return (float)(this._source.NextDouble() * 2.0 - 1.0);
    }

    public float Unit()
    {
        return (float)this._source.NextDouble();
    }

    /// <summary>A Fisher-Yates shuffle in place. Taking the first n of a shuffled index list
    /// is how every placement in this game picks distinct cells, which is also why no
    /// placement can ever land two things in one cell.</summary>
    public void Shuffle(int[] values)
    {
        if (values == null)
        {
            return;
        }

        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = this._source.Next(i + 1);
            int swap = values[i];
            values[i] = values[j];
            values[j] = swap;
        }
    }
}
