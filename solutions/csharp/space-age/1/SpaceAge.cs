public class SpaceAge
{
    private int age;
    public SpaceAge(int seconds)
    {
        age = seconds;
    }

    private const double SecondsToEarthYears = 31557600;
    private const double MercuryOP = 0.2408467;
    private const double VenusOP = 0.61519726;
    private const double EarthOP = 1.0;
    private const double MarsOP = 1.8808158;
    private const double JupiterOP = 11.862615;
    private const double SaturnOP = 29.447498;
    private const double UranusOP = 84.016846;
    private const double NeptuneOP = 164.79132;
    
    public double OnEarth() => (double)age / SecondsToEarthYears;

    public double OnMercury() => OnEarth() / MercuryOP;

    public double OnVenus() => OnEarth() / VenusOP;

    public double OnMars() => OnEarth() / MarsOP;

    public double OnJupiter() => OnEarth() / JupiterOP;

    public double OnSaturn() => OnEarth() / SaturnOP;

    public double OnUranus() => OnEarth() / UranusOP;

    public double OnNeptune() => OnEarth() / NeptuneOP;
}