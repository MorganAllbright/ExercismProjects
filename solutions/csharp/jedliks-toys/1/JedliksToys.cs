class RemoteControlCar
{
    public static RemoteControlCar Buy() => new RemoteControlCar();

    private float _distance = 0;
    private float _batteryPercent = 100;
    public string DistanceDisplay()  => $"Driven {_distance} meters";

    public string BatteryDisplay()
    {
        if (_batteryPercent > 0)
        {
             return $"Battery at {_batteryPercent}%";
        }
       return "Battery empty";
    }
    public void Drive()
    {
        if (_batteryPercent > 0 )
        {
            _distance = _distance+20;
        _batteryPercent--;
        }
        
    }
}
