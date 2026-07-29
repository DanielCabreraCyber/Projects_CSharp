static class LogLine
{
    public static string Message(string logLine)
    {
        var a = logLine.IndexOf(']');
        var b = logLine.Substring(a + 2);
        return b.Trim();
        
        throw new NotImplementedException("Please implement the (static) LogLine.Message() method");
    }

    public static string LogLevel(string logLine)
    {
        var a = logLine.IndexOf(']');
        var logLevel = logLine.Substring(1, a - 1);
        logLevel = logLevel.ToLower();
        return logLevel.Trim();
        throw new NotImplementedException("Please implement the (static) LogLine.LogLevel() method");
    }

    public static string Reformat(string logLine)
    {
        var a = logLine.IndexOf(']');
        var logLevel = logLine.Substring(1, a - 1);
        var message = logLine.Substring(a+2);
        return $"{message.Trim()} ({logLevel.ToLower()})";
        throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
    }
}
