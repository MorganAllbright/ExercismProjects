static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        if (balance < 0)
        {
            return 3.213f;
        }
        else if (balance < 1000)
        {
            return 0.5f;
        }
        else if (balance < 5000)
        {
            return 1.621f;
        }
        else return 2.475f;
        
    }

    public static decimal Interest(decimal balance) => balance * Convert.ToDecimal(InterestRate(balance)*0.01);

    public static decimal AnnualBalanceUpdate(decimal balance) => Convert.ToDecimal(balance+Interest(balance));

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        decimal currentBalance = balance;
        int years = 0;
        while (currentBalance < targetBalance)
        {
            currentBalance = AnnualBalanceUpdate(currentBalance);
            years++;
        }
        return years;
    }
}
