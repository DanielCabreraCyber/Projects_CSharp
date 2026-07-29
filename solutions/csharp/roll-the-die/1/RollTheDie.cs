public class Player
{

    private readonly Random rand = new Random();
    
    public int RollDie() => rand.Next(1,19);

    public double GenerateSpellStrength() => rand.NextDouble() * 100;
}
