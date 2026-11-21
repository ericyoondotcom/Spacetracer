public struct BandGains
{
    float hz125;
    float hz250;
    float hz500;
    float hz1000;
    float hz2000;
    float hz4000;

    public BandGains(float hz125, float hz250, float hz500, float hz1000, float hz2000, float hz4000)
    {
        this.hz125 = hz125;
        this.hz250 = hz250;
        this.hz500 = hz500;
        this.hz1000 = hz1000;
        this.hz2000 = hz2000;
        this.hz4000 = hz4000;
    }

    public static BandGains One => new BandGains(1f, 1f, 1f, 1f, 1f, 1f);

    public float this[int band]
    {
        get
        {
            switch(band)
            {
                case 0: return hz125;
                case 1: return hz250;
                case 2: return hz500;
                case 3: return hz1000;
                case 4: return hz2000;
                case 5: return hz4000;
                default: throw new System.IndexOutOfRangeException();
            }
        }
        set
        {
            switch(band)
            {
                case 0: hz125 = value; break;
                case 1: hz250 = value; break;
                case 2: hz500 = value; break;
                case 3: hz1000 = value; break;
                case 4: hz2000 = value; break;
                case 5: hz4000 = value; break;
                default: throw new System.IndexOutOfRangeException();
            }
        }
    }

    public float Sum()
    {
        return hz125 + hz250 + hz500 + hz1000 + hz2000 + hz4000;
    }

    public static BandGains operator *(BandGains a, BandGains b)
    {
        return new BandGains(a.hz125 * b.hz125, a.hz250 * b.hz250, a.hz500 * b.hz500, a.hz1000 * b.hz1000, a.hz2000 * b.hz2000, a.hz4000 * b.hz4000);
    }

    public static BandGains operator *(BandGains a, float scale)
    {
        return new BandGains(a.hz125 * scale, a.hz250 * scale, a.hz500 * scale, a.hz1000 * scale, a.hz2000 * scale, a.hz4000 * scale);
    }
}
