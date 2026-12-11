public static class Monitor
{
    public const int Width = 20;

    public static string RenderGraph(int[] values)
    {
        char[] columns = new char[Width];

        for (int i = 0; i < Width; i++)
        {
            int index = values.Length - Width + i;

            if (index >= 0 && values[index] >= 50)
            {
                columns[i] = '#';
            }
            else
            {
                columns[i] = '.';
            }
        }

        return new string(columns);
    }

    public static int[] AddValue(int[] history, int value)
    {
        int length = Math.Min(history.Length + 1, Width);
        int start = history.Length + 1 - length;
        int[] result = new int[length];

        for (int i = 0; i < length - 1; i++)
        {
            result[i] = history[start + i];
        }

        result[length - 1] = value;
        return result;
    }
}

internal class Program
{
    private static int[] cpuHistory = new int[0];
    private static int[] ramHistory = new int[0];
    private static int[] temperatureHistory = new int[0];

    private static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            ReplayFile(args[0]);
            return;
        }

        var monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения программы нажмите Enter.");

        Console.ReadLine();

        monitor.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        cpuHistory = Monitor.AddValue(cpuHistory, ToPercent(cpu));
        ramHistory = Monitor.AddValue(ramHistory, ToPercent(ram));
        temperatureHistory = Monitor.AddValue(temperatureHistory, ToPercent(temperature));

        Console.Clear();
        Console.WriteLine($"CPU:         {cpu}%");
        Console.WriteLine($"RAM:         {ram}%");
        Console.WriteLine($"Temperature: {temperature} °C");
        Console.WriteLine();
        Console.WriteLine("CPU  " + Monitor.RenderGraph(cpuHistory));
        Console.WriteLine("RAM  " + Monitor.RenderGraph(ramHistory));
        Console.WriteLine("TEMP " + Monitor.RenderGraph(temperatureHistory));
        Console.WriteLine();
        Console.WriteLine("Для завершения программы нажмите Enter.");
    }

    private static int ToPercent(double value)
    {
        return (int)Math.Round(value, MidpointRounding.AwayFromZero);
    }

    private static void ReplayFile(string path)
    {
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 3)
            {
                continue;
            }

            OnDataReceived(
                double.Parse(parts[0]),
                double.Parse(parts[1]),
                double.Parse(parts[2]));
        }
    }
}