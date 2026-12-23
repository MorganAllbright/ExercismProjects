class Lasagna
{
    public int ExpectedMinutesInOven ()
    {
        return 40;
    }


    public int RemainingMinutesInOven (int currentTime)
    {
        return ExpectedMinutesInOven() - currentTime;
    }


    public int PreparationTimeInMinutes (int layers)
    {
        return layers * 2;
    }

    public int ElapsedTimeInMinutes (int layers, int currentTime)
    {
        return PreparationTimeInMinutes(layers) + currentTime;
    }
}
