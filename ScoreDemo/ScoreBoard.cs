// ============================================================================
// GIK299 – Exempel: ScoreBoard
// En klass som håller spelare och poäng i två arrayer och kan hitta högsta
// och lägsta poäng, sortera utan att ändra originalet och räkna ut medianen.
// ============================================================================

namespace ScoreDemo;

public class ScoreBoard
{
    // players[i] har poängen scores[i]
    private string[] players;
    private int[] scores;

    public ScoreBoard(string[] players, int[] scores)
    {
        this.players = players;
        this.scores = scores;
    }

    public void PrintAll()
    {
        for (int i = 0; i < players.Length; i++)
        {
            Console.WriteLine($"  {players[i],-10}{scores[i],6}");
        }
    }

    // Skriver ut alla spelare som delar på högsta poängen
    public void PrintHighest()
    {
        int highest = scores[0];
        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] > highest)
            {
                highest = scores[i];
            }
        }

        Console.WriteLine($"Högsta poäng: {highest}");
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] == highest)
            {
                Console.WriteLine($"  {players[i]}");
            }
        }
    }

    public void PrintLowest()
    {
        int lowest = scores[0];
        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] < lowest)
            {
                lowest = scores[i];
            }
        }

        Console.WriteLine($"Lägsta poäng: {lowest}");
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] == lowest)
            {
                Console.WriteLine($"  {players[i]}");
            }
        }
    }

    // Sorterar en array med index i stället för poängen själva, så att
    // players och scores ligger kvar i ursprunglig ordning
    public void PrintSortedDescending()
    {
        int[] order = new int[scores.Length];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }

        // Bubbelsortering: byt plats på två grannar om de ligger i fel ordning
        for (int pass = 0; pass < order.Length - 1; pass++)
        {
            for (int j = 0; j < order.Length - 1 - pass; j++)
            {
                if (scores[order[j]] < scores[order[j + 1]])
                {
                    int temp = order[j];
                    order[j] = order[j + 1];
                    order[j + 1] = temp;
                }
            }
        }

        for (int place = 0; place < order.Length; place++)
        {
            int index = order[place];
            Console.WriteLine($"  {place + 1}. {players[index],-10}{scores[index],6}");
        }
    }

    public double GetMedian()
    {
        // Sortera en kopia så att originalet inte ändras
        int[] sorted = new int[scores.Length];
        Array.Copy(scores, sorted, scores.Length);
        Array.Sort(sorted);

        int middle = sorted.Length / 2;
        if (sorted.Length % 2 == 0)
        {
            // Jämnt antal: medianen ligger mitt emellan de två mittersta
            return (sorted[middle - 1] + sorted[middle]) / 2.0;
        }

        return sorted[middle];
    }
}
