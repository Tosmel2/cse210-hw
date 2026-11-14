using System;

// Exceeding Requirements:
// 1. Expanded the prompt list beyond the minimum requirement to include diverse reflection prompts.
// 2. Implemented full RFC-compliant CSV serialization and deserialization with proper quote 
//    escaping and comma handling so that saved journal files open natively and cleanly in Microsoft Excel.
// 3. Added input validation for the menu and file paths to ensure smooth user navigation.

class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();
        PromptGenerator promptGenerator = new PromptGenerator();
        string choice = "";

        Console.WriteLine("Welcome to the Journal Program!");

        while (choice != "5")
        {
            Console.WriteLine("\nPlease select one of the following choices:");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Save the journal to a file");
            Console.WriteLine("4. Load the journal from a file");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");
            
            choice = Console.ReadLine();

            if (choice == "1")
            {
                string prompt = promptGenerator.GetRandomPrompt();
                Console.WriteLine($"\nPrompt: {prompt}");
                Console.Write("> ");
                string entryText = Console.ReadLine();
                
                string date = DateTime.Now.ToShortDateString();
                Entry newEntry = new Entry(date, prompt, entryText);
                journal.AddEntry(newEntry);
                Console.WriteLine("Entry added successfully.");
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n--- Journal Entries ---");
                journal.DisplayAll();
                Console.WriteLine("-----------------------");
            }
            else if (choice == "3")
            {
                Console.Write("\nWhat is the filename? ");
                string filename = Console.ReadLine();
                journal.SaveToFile(filename);
            }
            else if (choice == "4")
            {
                Console.Write("\nWhat is the filename? ");
                string filename = Console.ReadLine();
                if (System.IO.File.Exists(filename))
                {
                    journal.LoadFromFile(filename);
                }
                else
                {
                    Console.WriteLine("File not found. Please check the filename and try again.");
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine("\nThank you for journaling! Goodbye.");
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please enter a number between 1 and 5.");
            }
        }
    }
}