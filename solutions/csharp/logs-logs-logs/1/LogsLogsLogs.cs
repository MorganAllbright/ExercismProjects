enum LogLevel
{
    Trace,
    Debug,
    Info,
    Warning,
    Error,
    Fatal,
    Unknown
}

enum LogLevelAcronym
{
    Trc,
    Dbg,
    Inf,
    Wrn,
    Err,
    Ftl,
}

enum LogLevelShort
{
    Trace = 1,
    Debug = 2,
    Info = 4,
    Warning = 5,
    Error = 6,
    Fatal = 42,
    Unknown = 0
}

static class LogLine
{
    public static LogLevel ParseLogLevel(string logLine)
    {
        var text = logLine.Substring(1, 3);
        if (Enum.TryParse<LogLevelAcronym>(text, true, out var found))
        {
            return (LogLevel)(int)found;
        }
        
        return LogLevel.Unknown;
    }

    public static string OutputForShortLog(LogLevel logLevel, string message)
    {
        var code = (int)Enum.Parse<LogLevelShort>(logLevel.ToString());
        return $"{code}:{message}";
    }
}
