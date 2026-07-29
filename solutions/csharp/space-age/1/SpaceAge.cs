public class SpaceAge
{
    public int segYear = 31557600;

    private readonly double seconds; 
    
    public SpaceAge(int seconds) => this.seconds = seconds;

    public double OnEarth() => seconds / (segYear * 1);

    public double OnMercury() => seconds / (segYear * 0.2408467);

    public double OnVenus()=> seconds / (segYear * 0.61519726);

    public double OnMars() => seconds / (segYear * 1.8808158);

    public double OnJupiter()=> seconds / (segYear * 11.862615);

    public double OnSaturn()=> seconds / (segYear * 29.447498);

    public double OnUranus()=> seconds / (segYear * 84.016846);

    public double OnNeptune()=> seconds / (segYear * 164.79132);
}