static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        switch (speed)
        {
            case 0: return 0; break;
            case 1: return 1; break;
            case 2: return 1; break;
            case 3: return 1; break;
            case 4: return 1; break;
            case 5: return .9; break;
            case 6: return .9; break;
            case 7: return .9; break;
            case 8: return .9; break;
            case 9: return .8; break;
            case 10: return .77; break;
        }
        return 0;
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        return SuccessRate(speed) * (221*speed);
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        return (int)Math.Floor(ProductionRatePerHour(speed)/60);
    }
}
