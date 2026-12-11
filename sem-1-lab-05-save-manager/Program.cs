using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;

namespace sem_1_lab_05_save_manager;

public class Program
{
    public static void Main(string[] args)
    {
        List<SaveEntry> mysaves = LoadIndex();
        Console.WriteLine($"Успешно загружено сохранений: {mysaves.Count}");
    }

    public static List<SaveEntry> LoadIndex()
    {
        string text = File.ReadAllText("index.json");
        List<SaveEntry> saves = JsonConvert.DeserializeObject<List<SaveEntry>>(text);
        return saves;
    }
}

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }
}

public class SaveEntry
{
    public string Name { get; set; }
    public string File { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    public double X { get; set; }
    public double Y { get; set; }
}