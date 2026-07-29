class RemoteControlCar
{
    private readonly int speed;
    private readonly int batteryDrain;
    private int battery = 100;
    private int distance = 0;
    
    public RemoteControlCar(int speed, int batteryDrain){
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => battery < batteryDrain;

    public int DistanceDriven() => distance;

    public void Drive() {
        if(BatteryDrained()) return;

        battery -= batteryDrain;
        distance += speed;
        
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50,4);
}

class RaceTrack
{
    private readonly int distance = 0;

    public RaceTrack(int distance) => this.distance = distance;
    
    public bool TryFinishTrack(RemoteControlCar car)
    {
        while(!car.BatteryDrained()){
            car.Drive();

            if(car.DistanceDriven() >= distance)
                return true;
        }
        return false;
    }
}
