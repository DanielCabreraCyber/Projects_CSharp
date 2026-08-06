public struct Coord 
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public struct Plot
{
    public Plot (Coord a, Coord b, Coord x, Coord y)
    {
        A = a;
        B = b;
        C = x;
        D = y;
    }

    public Coord A {get;}
    public Coord B{get;}
    public Coord C{get;}
    public Coord D{get;}

    public int LongestSide{

        get{
            var xs = new[] {A.X, B.X, C.X, D.X};
            var ys = new[] {A.Y, B.Y, C.Y, D.Y};

            return Math.Max(xs.Max() - xs.Min(), ys.Max() - ys.Min());
        }
    }
}


public class ClaimsHandler
{
    private Plot lastClaim;

    private readonly HashSet<Plot> registered = new HashSet<Plot>();
    
    public bool IsClaimStaked(Plot plot) => registered.Contains(plot);

    public void StakeClaim(Plot plot)
    {
        registered.Add(plot);
        lastClaim = plot;
    }

    public bool IsLastClaim(Plot plot) => lastClaim.Equals(plot);
    
    public Plot GetClaimWithLongestSide() => registered.MaxBy(p => p.LongestSide);
}
