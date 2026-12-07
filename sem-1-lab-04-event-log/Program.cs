using System.IO;

namespace sem_1_lab_04_event_log;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}
public class Program
{
    static void Main(string[] args)
    {
        string[] lines = File.ReadAllLines("event_server.log");
        Console.WriteLine(lines.Length);

        string line = lines[0];

        LogEntry entry = new LogEntry();
        entry.Timestamp = DateTime.Parse(line.Substring(0, 23));
        int firstOpenBracket = line.IndexOf('[');
        int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
        int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
        int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

        entry.Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
        entry.Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
        entry.Message = line.Substring(secondCloseBracket + 2);

        string vremya = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");

        Console.WriteLine($"{vremya} | {entry.Level} | {entry.Category} | {entry.Message}\n");

        LogEntry[] entries = ParseLog(lines);
        Console.WriteLine(entries.Length);
        Console.WriteLine($"{entries[0].Timestamp} {entries[0].Level} {entries[0].Category} {entries[0].Message}");
        Console.WriteLine($"{entries[entries.Length - 1].Timestamp} {entries[entries.Length - 1].Level} {entries[entries.Length - 1].Category} {entries[entries.Length - 1].Message}");
        Console.WriteLine(GetServerStatus(entries));
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] result = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            LogEntry entry = new LogEntry();
            entry.Timestamp = DateTime.Parse(line.Substring(0, 23));
            int firstOpenBracket = line.IndexOf('[');
            int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
            int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
            int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

            entry.Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
            entry.Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
            entry.Message = line.Substring(secondCloseBracket + 2);

            result[i] = entry;
        }
        return result;
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        LogEntry[] result = new LogEntry[entries.Length];
        int resultCount = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                result[resultCount] = entries[i];
                resultCount++;
            }
        }

        LogEntry[] final = new LogEntry[resultCount];
        Array.Copy(result, final, resultCount);
        return final;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        LogEntry[] result = new LogEntry[entries.Length];
        int resultCount = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result[resultCount] = entries[i];
                resultCount++;
            }
        }

        LogEntry[] final = new LogEntry[resultCount];
        Array.Copy(result, final, resultCount);
        return final;
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        LogEntry[] result = new LogEntry[entries.Length];
        int resultCount = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                result[resultCount] = entries[i];
                resultCount++;
            }
        }

        LogEntry[] final = new LogEntry[resultCount];
        Array.Copy(result, final, resultCount);
        return final;
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        LogEntry[] result = new LogEntry[entries.Length];
        int resultCount = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.ToLower().Contains(text.ToLower()))
            {
                result[resultCount] = entries[i];
                resultCount++;
            }
        }

        LogEntry[] final = new LogEntry[resultCount];
        Array.Copy(result, final, resultCount);
        return final;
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
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен: " + entries[i].Message;
            }
        }

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Error")
            {
                return "Есть ошибки: требуется проверка";
            }
        }

        return "Сервер работает штатно";
    }
}