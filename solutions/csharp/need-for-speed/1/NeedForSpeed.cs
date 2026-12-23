class RemoteControlCar
{
    // TODO: define the constructor for the 'RemoteControlCar' class
    public int _speed = 5;
    public int _batteryDrain = 2;
    private int _distance = 0;
    private int _batteryPercent = 100;
    
    public RemoteControlCar (int speed, int batteryDrain)
    {
        _speed = speed;
        _batteryDrain = batteryDrain;
    }

    public bool BatteryDrained()
    {
        return _batteryPercent < _batteryDrain;
    }

    public int DistanceDriven() => _distance;
    public void Drive()
    {
        if (_batteryPercent >= _batteryDrain)
        {
            _distance = _distance + _speed;
            _batteryPercent = _batteryPercent - _batteryDrain;
        }

    }

    public static RemoteControlCar Nitro()
    {
        return new RemoteControlCar(50,4);
    }
}

class RaceTrack
{
    // TODO: define the constructor for the 'RaceTrack' class
    int _distance = 800;
    public RaceTrack (int distance)
    {
        _distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        int driveTimes = (int)Math.Ceiling((double)_distance / car._speed);
        return (driveTimes * car._batteryDrain)<=100;
    }
}
