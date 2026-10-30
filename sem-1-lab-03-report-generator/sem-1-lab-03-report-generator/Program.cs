namespace CsLabs;
public class Program
{
    public static string BuildReport(string[] lines)
    {
        bool inEvent = false;
        string date = "";
        string winner = "";
        int winnerPoints = 0;
        string eventItem = "";
        string players = "";
        int reward = 0;
        int warnings = 0;
        int errors = 0;
        foreach (string line in lines)
        {
            if (line.Contains("Событие началось: Восстание Ледяного Пламени"))
            {
                inEvent = true;
                string partDate = line.Substring(0, 10);
                DateTime bufferDate = DateTime.Parse(partDate);
                date = bufferDate.ToString("dd.MM.yyyy");
            }   

            if (inEvent)
            {
                if (line.Contains("объявлены победителями события") && line.Contains("[Reward]"))
                {
                    int startWinner = line.IndexOf("[Reward]") + "[Reward] ".Length;
                    int endWinner = line.IndexOf(" объявлены");
                    winner = line.Substring(startWinner, endWinner - startWinner);
                }

                if (line.Contains("получили") && line.Contains("очков события") && line.Contains("[Reward]") && !line.Contains("утешительную"))
                {
                    int startPoints = line.IndexOf("получили") + "получили ".Length;
                    int endPoints = line.IndexOf(" очков");
                    winnerPoints = int.Parse(line.Substring(startPoints, endPoints - startPoints));
                }
                
                if (line.Contains("[Loot]") && line.Contains("получили ивентовый предмет:"))
                {
                    int startItem = line.IndexOf("предмет:") + " предмет:".Length;
                    eventItem = line.Substring(startItem);
                }

                if (line.Contains("утешительную награду:") && line.Contains("[Reward]"))
                {
                    int startPlayers = line.IndexOf("[Reward]") + "[Reward] ".Length;
                    int endPlayers = line.IndexOf(" получили");
                    players = line.Substring(startPlayers, endPlayers - startPlayers);

                    int startReward = line.IndexOf("награду:") + "награду: ".Length;
                    int endReward = line.IndexOf(" очков");
                    reward = int.Parse(line.Substring(startReward, endReward - startReward));
                }

                if (line.Contains("[Warning]")) warnings += 1;

                if (line.Contains("[Error]")) errors += 1;
            }

            if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто")) break;

            string[] words = players.Split(' ');
            if (words.Length == 2)
            {
                string firstWord = words[0].Substring(0, words[0].Length - 2) + "ых";
                string secondWord = words[1].Substring(0, words[1].Length - 1) + "ов";
                players = firstWord + " " + secondWord;
            }
        }
        string result = "# Итоги события: Восстание Ледяного Пламени\n\n";
        result += $"Дата: {date:dd.MM.yyyy}\n";
        result += $"Победитель: {winner}\n";
        result += $"Очки победителя: {winnerPoints}\n";
        result += $"Ивентовый предмет: {eventItem}\n";
        result += $"Утешительная награда {reward}\n";
        result += $"Предупреждений во время события: {warnings}\n";
        result += $"Ошибок во время события: {errors}";

        return result;
    }

    static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        string result = BuildReport(lines);
        Console.WriteLine(result);
    }
}