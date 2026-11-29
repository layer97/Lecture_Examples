using System.Globalization;
using System.Text.RegularExpressions;

public record Entry(DateTime Date, string Level, string Message, string? UserAgent = null);
public static class Parser
{
    static readonly Regex Apache = new("""^(\S+) \S+ \S+ \[([^\]]+)\] "([^"]+)" (\d{3}) (\d+|-)(?: "[^"]*" "([^"]*)")?$""", RegexOptions.CultureInvariant);
    public static Entry? Parse(string line)
    {
        var m = Apache.Match(line);
        if (m.Success)
        {
            var stamp = m.Groups[2].Value;
            if (stamp.Length < 5 || !DateTimeOffset.TryParseExact(stamp.Insert(stamp.Length-2, ":"), "dd/MMM/yyyy:HH:mm:ss zzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return null;
            var status = int.Parse(m.Groups[4].Value);
            var agent = m.Groups[6].Success ? m.Groups[6].Value : null;
            return new(date.UtcDateTime, status >= 500 ? "Error" : status >= 400 ? "Warning" : "Info",
                $"{m.Groups[1]} {m.Groups[3]} {status} {m.Groups[5]}" + (agent == null ? "" : $" UA={agent}"), agent);
        }
        var parts = line.Split('|', 3);
        return parts.Length == 3 && DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var timestamp)
            ? new(timestamp, parts[1].Trim(), parts[2].Trim()) : null;
    }
}

public interface ISink { void Write(Entry entry, string text); }
public class MemorySink : ISink
{
    public List<string> Lines { get; } = [];
    public void Write(Entry entry, string text) => Lines.Add(text);
}
public class ConsoleSink : ISink
{
    public void Write(Entry entry, string text)
    {
        var previous = Console.ForegroundColor;
        try { Console.ForegroundColor = entry.Level is "Error" or "Critical" ? ConsoleColor.Red : ConsoleColor.Gray; Console.WriteLine(text); }
        finally { Console.ForegroundColor = previous; }
    }
}
public class FileSink : ISink
{
    public void Write(Entry entry, string text) => File.AppendAllText($"logs-{DateTime.Now:yyyyMMdd}.txt", text + Environment.NewLine);
}
public static class Severity
{
    public static int Rank(string value) => value switch { "Debug" => 0, "Warning" => 2, "Error" => 3, "Critical" => 4, _ => 1 };
}
public class Formatter
{
    public string Format(Entry e, string format) => format switch
    {
        "plain" => $"{e.Date:yyyy-MM-dd HH:mm:ss} [{e.Level}] {e.Message}",
        "csv" => $"{e.Date:O};{e.Level};{e.Message}",
        "json" => "{\"date\":\"" + e.Date.ToString("O") + "\",\"level\":\"" + e.Level.ToLowerInvariant() + "\",\"message\":\"" + e.Message.Replace("\"", "\\\"") + "\"}",
        _ => e.Message
    };
}
public class Pipeline(IEnumerable<ISink> sinks, Formatter formatter)
{
    public (int Written, int Skipped) Run(IEnumerable<string> lines, string minimum = "Info", string format = "plain")
    {
        int written = 0, skipped = 0;
        foreach (var line in lines)
        {
            var item = Parser.Parse(line);
            if (item == null || Severity.Rank(item.Level) < Severity.Rank(minimum)) { skipped++; continue; }
            var text = formatter.Format(item, format);
            foreach (var sink in sinks) sink.Write(item, text);
            written++;
        }
        return (written, skipped);
    }
}
