using Newtonsoft.Json;

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class SaveEntry
{
    public string Name { get; set; }

    [JsonProperty("file")]
    public string FileName { get; set; }

    public DateTime UpdatedAt { get; set; }
}

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; } = new Position();
    public int Health { get; set; }
    public List<string> Inventory { get; set; } = new List<string>();
}

public class Program
{
    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Ошибка: файл индекса не найден: " + indexPath);
            return null;
        }

        try
        {
            string text = File.ReadAllText(indexPath);
            List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(text);
            if (entries == null)
            {
                Console.WriteLine("Ошибка: файл индекса пуст.");
                return null;
            }
            return entries;
        }
        catch (JsonException)
        {
            Console.WriteLine("Ошибка: файл индекса содержит некорректный JSON.");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(path))
        {
            Console.WriteLine("Ошибка: файл сохранения не найден: " + path);
            return null;
        }

        try
        {
            string text = File.ReadAllText(path);
            SaveData save = JsonConvert.DeserializeObject<SaveData>(text);
            if (save == null)
            {
                Console.WriteLine("Ошибка: файл сохранения пуст: " + path);
                return null;
            }
            return save;
        }
        catch (JsonException)
        {
            Console.WriteLine("Ошибка: файл сохранения содержит некорректный JSON: " + path);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("Сохранение: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координаты: X=" + save.Position.X + ", Y=" + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.WriteLine("Инвентарь:");
        if (save.Inventory.Count == 0)
        {
            Console.WriteLine("  (пусто)");
        }
        foreach (string item in save.Inventory)
        {
            Console.WriteLine("  - " + item);
        }
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(sourcePath))
        {
            Console.WriteLine("Ошибка: файл сохранения не найден, копия не создана.");
            return;
        }

        Directory.CreateDirectory(backupsDirectory);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        File.Copy(sourcePath, backupPath, true);
        Console.WriteLine("Резервная копия создана.");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);

        if (!File.Exists(backupPath))
        {
            Console.WriteLine("Резервной копии нет, ничего не изменено.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string savePath = Path.Combine(savesDirectory, entry.FileName);
        File.Copy(backupPath, savePath, true);
        Console.WriteLine("Сохранение восстановлено из копии.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);

        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine("Файл сохранения удалён.");
        }
        else
        {
            Console.WriteLine("Файл сохранения не найден, удаляю запись из индекса.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
    }


    static void ShowList(List<SaveEntry> entries)
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("Сохранений нет.");
            return;
        }
        foreach (SaveEntry entry in entries)
        {
            Console.WriteLine(entry.Name + " | " + entry.FileName + " | " + entry.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss"));
        }
    }

    static SaveEntry AskEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        string name = Console.ReadLine();
        SaveEntry entry = FindByName(entries, name);
        if (entry == null)
        {
            Console.WriteLine("Сохранение не найдено.");
        }
        return entry;
    }

    static void EditSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        SaveData save = LoadSave(savesDirectory, entry);
        if (save == null)
        {
            return;
        }

        Console.WriteLine("Пустая строка = оставить без изменений.");

        Console.Write("Карта (" + save.Map + "): ");
        string input = Console.ReadLine();
        if (input != "")
        {
            save.Map = input;
        }

        Console.Write("Координата X (" + save.Position.X + "): ");
        input = Console.ReadLine();
        if (input != "")
        {
            int x;
            if (int.TryParse(input, out x))
            {
                save.Position.X = x;
            }
            else
            {
                Console.WriteLine("Не число, X не изменён.");
            }
        }

        Console.Write("Координата Y (" + save.Position.Y + "): ");
        input = Console.ReadLine();
        if (input != "")
        {
            int y;
            if (int.TryParse(input, out y))
            {
                save.Position.Y = y;
            }
            else
            {
                Console.WriteLine("Не число, Y не изменён.");
            }
        }

        Console.Write("Здоровье (" + save.Health + "): ");
        input = Console.ReadLine();
        if (input != "")
        {
            int health;
            if (int.TryParse(input, out health))
            {
                save.Health = health;
            }
            else
            {
                Console.WriteLine("Не число, здоровье не изменено.");
            }
        }

        Console.Write("Инвентарь через запятую (" + string.Join(", ", save.Inventory) + "): ");
        input = Console.ReadLine();
        if (input != "")
        {
            save.Inventory.Clear();
            string[] items = input.Split(',');
            foreach (string item in items)
            {
                string trimmed = item.Trim();
                if (trimmed != "")
                {
                    save.Inventory.Add(trimmed);
                }
            }
        }

        SaveGame(savesDirectory, entry, save);
        entry.UpdatedAt = DateTime.Now;
        SaveIndex(indexPath, entries);
        Console.WriteLine("Сохранение записано.");
    }

    static void Main(string[] args)
    {
        string indexPath = "index.json";
        string savesDirectory = "saves";
        string backupsDirectory = "backups";

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        List<SaveEntry> entries = LoadIndex(indexPath);
        if (entries == null)
        {
            Console.WriteLine("Программа завершена.");
            return;
        }

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные персонажа");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выйти");
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ShowList(entries);
            }
            else if (choice == "2")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    SaveData save = LoadSave(savesDirectory, entry);
                    if (save != null)
                    {
                        PrintSave(entry, save);
                    }
                }
            }
            else if (choice == "3")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    EditSave(savesDirectory, indexPath, entries, entry);
                }
            }
            else if (choice == "4")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    CreateBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "5")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    RestoreBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "6")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    DeleteSave(savesDirectory, indexPath, entries, entry);
                }
            }
            else if (choice == "7")
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Неверный пункт меню.");
            }
        }
    }
}