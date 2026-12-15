// ============================================================================
// GIK299 – Exempel: ScoreBoard
// Startpunkt. Skapar två ScoreBoard-objekt, ett med jämnt och ett med udda
// antal spelare, och anropar deras metoder.
// ============================================================================

namespace ScoreDemo;

internal class Program
{
    static void Main(string[] args)
    {
        // Ada och Grace delar förstaplatsen, Alan och Dennis delar sistaplatsen
        string[] players = { "Ada", "Linus", "Grace", "Alan", "Margaret", "Dennis" };
        int[] scores = { 1200, 850, 1200, 640, 975, 640 };
        ScoreBoard board = new ScoreBoard(players, scores);

        Console.WriteLine("Alla spelare:");
        board.PrintAll();
        Console.WriteLine();

        board.PrintHighest();
        board.PrintLowest();
        Console.WriteLine();

        Console.WriteLine("Topplista:");
        board.PrintSortedDescending();
        Console.WriteLine();

        Console.WriteLine("Ordningen i originalet är oförändrad:");
        board.PrintAll();
        Console.WriteLine();

        Console.WriteLine($"Median (jämnt antal): {board.GetMedian()}");

        string[] team = { "Barbara", "Ken", "Bjarne", "Anders", "Guido" };
        int[] teamScores = { 300, 450, 120, 450, 275 };
        ScoreBoard teamBoard = new ScoreBoard(team, teamScores);
        Console.WriteLine($"Median (udda antal): {teamBoard.GetMedian()}");
    }
}
