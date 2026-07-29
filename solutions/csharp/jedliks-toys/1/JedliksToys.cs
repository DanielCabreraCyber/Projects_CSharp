class RemoteControlCar
{
    public int meters = 0;
    public int cont;
        
    public static RemoteControlCar Buy()
    {
       return new RemoteControlCar();
    }

    public string DistanceDisplay() {
        
        if(meters == 0){
            return "Driven 0 meters";
        }else{
            return $"Driven {meters} meters";
        }
    } 

    public string BatteryDisplay()
    {
        if(meters < 2000){
            return $"Battery at {100-cont}%";
        }else{
            return "Battery empty";
        }
    }

    public void Drive()
    {
        if(meters < 2000){
            meters +=20;
            cont +=1;
        }
    }
}
