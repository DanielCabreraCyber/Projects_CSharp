public static class LogAnalysis 
{
    public static string SubstringAfter(this string str, string str2) => str[(str.IndexOf(str2) + str2.Length)..];

    public static string SubstringBetween(this string str, string str2, string str3) => str[(str.IndexOf(str2) + str2.Length) .. str.IndexOf(str3)].Trim();  
    
    public static string Message(this string str) => str[(str.IndexOf(':') +1 )..].Trim(); 

    public static string LogLevel(this string str) => str[1 .. str.IndexOf("]")].Trim();
}