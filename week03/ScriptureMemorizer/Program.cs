using System;

class Program
{
    static void Main(string[] args)
    {
        
        Reference reference = new Reference("Proverbs", 3, 5, 6);
        string text = "Trust with all your heart and do not rely on your own understanding; in all your ways acknowledge guidance, and your paths will be made straight.";

        Scripture scripture = new Scripture(reference, text);
        const int wordsPerStep = 3;

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.Write("Press Enter to hide more words or type 'quit' to exit: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            scripture.HideRandomWords(wordsPerStep);
        }
    }
}