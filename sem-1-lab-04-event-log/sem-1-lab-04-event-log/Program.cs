namespace CsLabs;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            entries[i] = new LogEntry();

            entries[i].Timestamp = DateTime.Parse(line.Substring(0, 23));

            int levelStart = line.IndexOf('[');
            int levelEnd = line.IndexOf(']', levelStart);
            int categoryStart = line.IndexOf('[', levelEnd);
            int categoryEnd = line.IndexOf(']', categoryStart);

            entries[i].Level = line.Substring(levelStart + 1, levelEnd - levelStart - 1);
            entries[i].Category = line.Substring(categoryStart + 1, categoryEnd - categoryStart - 1);
            entries[i].Message = line.Substring(categoryEnd + 2);
        }
        return entries;
    }

    private static LogEntry[] CollectMatches(LogEntry[] entries, bool[] matches)
    {
        int count = 0;
        for (int i = 0; i < matches.Length; i++)
        {
            if (matches[i])
            {
                count++;
            }
        }

        LogEntry[] result = new LogEntry[count];
        int position = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (matches[i])
            {
                result[position] = entries[i];
                position++;
            }
        }
        return result;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        bool[] matches = new bool[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            matches[i] = entries[i].Timestamp.Date == date.Date;
        }
        return CollectMatches(entries, matches);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        bool[] matches = new bool[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            matches[i] = entries[i].Level == level;
        }
        return CollectMatches(entries, matches);
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        bool[] matches = new bool[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            matches[i] = entries[i].Category == category;
        }
        return CollectMatches(entries, matches);
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        string lowerText = text.ToLower();

        bool[] matches = new bool[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            matches[i] = entries[i].Message.ToLower().Contains(lowerText);
        }
        return CollectMatches(entries, matches);
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }
        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasFatalServerEntry = false;
        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                hasFatalServerEntry = true;
            }
            if (entries[i].Level == "Error")
            {
                hasError = true;
            }
        }

        if (hasFatalServerEntry) return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        if (hasError) return "Есть ошибки: требуется проверка";
        return "Сервер работает штатно";
    }

    static void Main()
    {

    }
}