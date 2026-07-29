class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek() {
        return new[] {0,2,5,3,7,8,4};
    }
    
    public int Today() => birdsPerDay.Last();
    
    public void IncrementTodaysCount() => birdsPerDay[birdsPerDay.Length - 1] = birdsPerDay.Last() + 1;

    public bool HasDayWithoutBirds() {
        foreach(var p in birdsPerDay){
           if( p == 0) return true;
        }
        return false;
    }
    
    public int CountForFirstDays(int numberOfDays)
    {
       int sum = 0;
        for(int i = 0; i < numberOfDays; i++){
            sum += birdsPerDay[i];
        }
        return sum;
    }

    public int BusyDays()
    {
        int busyDays = 0;
        for(int i = 0; i < birdsPerDay.Length; i++){
            if(birdsPerDay[i] >= 5)
                busyDays++;
        }
        return busyDays;
    }
}
