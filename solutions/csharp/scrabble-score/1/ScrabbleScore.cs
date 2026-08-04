public static class ScrabbleScore
{
    public static int Score(string input) => input.Sum(letter => Scores.GetValueOrDefault(char.ToUpper(letter)));

public static readonly Dictionary<char, int> Scores = 
        new Dictionary<string, int>{
            ["AEIOULNRST"] = 1,
            ["DG"] = 2,
            ["BCMP"] = 3,
            ["FHVWY"] = 4,
            ["K"] = 5,
            ["JX"] = 8,
            ["QZ"] = 10,
        }
        .SelectMany(g => g.Key.Select(letter => (letter, g.Value)))
        .ToDictionary(x => x.letter, x => x.Value);
}