class RemoteControlCar
{
    private int _meters;
    private int _battery = 100;     
    private bool IsBatteryEmpty => _battery == 0;
    
    public static RemoteControlCar Buy() => new();
    
    public string DistanceDisplay() => $"Driven {_meters} meters";

    public string BatteryDisplay() => IsBatteryEmpty ? "Battery empty" : $"Battery at {_battery}%";

    public void Drive()
    {
        if(IsBatteryEmpty) return; 
        _meters += 20;
        _battery --;
    }
}