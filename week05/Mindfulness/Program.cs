using System;
using System.Collections.Generic;
using System.IO;

namespace MindfulnessProgram
{
    class Program
    {
        private static string _logFile = "mindfulness_log.txt";
        private static Dictionary<string, int> _activityCounts = new Dictionary<string, int>
        {
            { "Breathing", 0 },
            { "Reflecting", 0 },
            { "Listing", 0 },
            { "Grounding", 0 }
        };

        static void Main(string[] args)
        {
            LoadLog();

            // Instantiate activities once so non-repeating question/prompt pools persist across the session
            BreathingActivity breathing = new BreathingActivity();
            ReflectingActivity reflecting = new ReflectingActivity();
            ListingActivity listing = new ListingActivity();
            GratitudeActivity grounding = new GratitudeActivity();

            string choice = "";
            while (choice != "6")
            {
                Console.Clear();
                Console.WriteLine("Menu Options:");
                Console.WriteLine("  1. Start breathing activity");
                Console.WriteLine("  2. Start reflecting activity");
                Console.WriteLine("  3. Start listing activity");
                Console.WriteLine("  4. Start sensory grounding activity");
                Console.WriteLine("  5. View mindfulness activity log");
                Console.WriteLine("  6. Quit");
                Console.Write("Select a choice from the menu: ");
                
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        breathing.Run();
                        RecordActivity("Breathing");
                        break;
                    case "2":
                        reflecting.Run();
                        RecordActivity("Reflecting");
                        break;
                    case "3":
                        listing.Run();
                        RecordActivity("Listing");
                        break;
                    case "4":
                        grounding.Run();
                        RecordActivity("Grounding");
                        break;
                    case "5":
                        DisplayLog();
                        break;
                    case "6":
                        Console.WriteLine("\nThank you for taking time to be mindful today. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please select a number from 1 to 6.");
                        System.Threading.Thread.Sleep(1500);
                        break;
                }
            }
        }

        private static void RecordActivity(string activityKey)
        {
            if (_activityCounts.ContainsKey(activityKey))
            {
                _activityCounts[activityKey]++;
                SaveLog();
            }
        }

        private static void SaveLog()
        {
            List<string> lines = new List<string>();
            foreach (var entry in _activityCounts)
            {
                lines.Add($"{entry.Key}:{entry.Value}");
            }
            File.WriteAllLines(_logFile, lines);
        }

        private static void LoadLog()
        {
            if (File.Exists(_logFile))
            {
                string[] lines = File.ReadAllLines(_logFile);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(':');
                    if (parts.Length == 2 && _activityCounts.ContainsKey(parts[0]) && int.TryParse(parts[1], out int count))
                    {
                        _activityCounts[parts[0]] = count;
                    }
                }
            }
        }

        private static void DisplayLog()
        {
            Console.Clear();
            Console.WriteLine("=== Mindfulness Session History ===\n");
            int totalSessions = 0;

            foreach (var entry in _activityCounts)
            {
                Console.WriteLine($"  {entry.Key} Activity: {entry.Value} session(s) completed");
                totalSessions += entry.Value;
            }

            Console.WriteLine($"\nTotal Mindfulness Sessions Completed: {totalSessions}");
            Console.WriteLine("\nPress Enter to return to the menu...");
            Console.ReadLine();
        }
    }
}