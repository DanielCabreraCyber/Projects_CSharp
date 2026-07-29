public static class LineUp
{
    public static string Format(string name, int number)
    {
                
        string last = (number % 100) switch{

        11 or 12 or 13 => "th",
        var n when n % 10 == 1 => "st",
        var n when n % 10 == 2 => "nd",
        var n when n % 10 == 3 => "rd",
        _ => "th",
        };

        return $"{name}, you are the {number}{last} customer we serve today. Thank you!";
    }
    
}
