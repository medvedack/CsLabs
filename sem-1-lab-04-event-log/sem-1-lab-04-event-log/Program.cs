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

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                count++;
            }
        }
        LogEntry[] dateEntries = new LogEntry[count];
        int position = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                dateEntries[position] = entries[i];
                position++;
            }
        }
        return dateEntries;
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }
        LogEntry[] levelEntries = new LogEntry[count];
        int position = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                levelEntries[position] = entries[i];
                position++;
            }
        }
        return levelEntries;
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                count++;
            }
        }
        LogEntry[] categoryEntries = new LogEntry[count];
        int position = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                categoryEntries[position] = entries[i];
                position++;
            }
        }
        return categoryEntries;
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.ToLower().Contains(text.ToLower()))
            {
                count++;
            }
        }
        LogEntry[] searchEntries = new LogEntry[count];
        int position = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.ToLower().Contains(text.ToLower()))
            {
                searchEntries[position] = entries[i];
                position++;
            }
        }
        return searchEntries;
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
        bool hasError = false;
        bool hasFatal = false;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                hasFatal = true;
            }
            if (entries[i].Level == "Error")
            {
                hasError = true;
            }
        }
        if (hasFatal) return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        if (hasError) return "Есть ошибки: требуется проверка";
        return "Сервер работает штатно";
    }

    static void Main()
    {

    }
}