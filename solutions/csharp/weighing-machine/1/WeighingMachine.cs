using System.Globalization;

public class WeighingMachine
{
    public WeighingMachine(int precision)
    {
        if (precision >= 0)
        {
            Precision = precision;
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(precision), "Precision cannot be negative.");
        }
    }
    public int Precision { get; }
    public double TareAdjustment { get; set; } = 5;
    private double _weight;
    public double Weight
    {
        get => _weight;
        set
        {
            if (value >= 0)
            {
                _weight = value;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Weight cannot be negative.");
            }
        }
    }
    public string DisplayWeight
    {
        get => $"{(Weight - TareAdjustment).ToString($"F{Precision}", CultureInfo.InvariantCulture)} kg";
    }
}
