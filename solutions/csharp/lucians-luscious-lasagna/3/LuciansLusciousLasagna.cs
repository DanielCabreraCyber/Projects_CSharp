class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() => 40;

    // TODO: define the 'RemainingMinutesInOven()' method

    public int RemainingMinutesInOven(int n) => ExpectedMinutesInOven() - n;

    // TODO: define the 'PreparationTimeInMinutes()' method

    public int PreparationTimeInMinutes(int n) => 2*n;
    

    // TODO: define the 'ElapsedTimeInMinutes()' method

    public int ElapsedTimeInMinutes(int n, int y) => PreparationTimeInMinutes(n) + y;
}