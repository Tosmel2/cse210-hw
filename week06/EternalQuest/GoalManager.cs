using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _streak;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _streak = 0;
    }

    public void Start()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    Console.WriteLine("Farewell on your Eternal Quest! Keep pressing forward.");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = Math.Max(1, (_score / 500) + 1);
        string title = GetTitleForLevel(level);
        Console.WriteLine($"=== Score: {_score} | Level {level} ({title}) | Streak: {_streak} ===");
    }

    private string GetTitleForLevel(int level)
    {
        if (level >= 10) return "Eternal Exemplar";
        if (level >= 7) return "Quest Champion";
        if (level >= 4) return "Guardian of Light";
        if (level >= 2) return "Wayfarer";
        return "Novice Seeker";
    }

    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Choose option 1 to create one!");
            return;
        }

        Console.WriteLine("Your Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Habit Setback)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine()?.Trim() ?? "Untitled Goal";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine()?.Trim() ?? "";

        int points = ReadInt("What is the amount of points associated with this goal? ");

        switch (typeChoice)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                Console.WriteLine("Simple Goal created.");
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                Console.WriteLine("Eternal Goal created.");
                break;

            case "3":
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                Console.WriteLine("Checklist Goal created.");
                break;

            case "4":
                _goals.Add(new NegativeGoal(name, description, Math.Abs(points)));
                Console.WriteLine("Negative Goal created.");
                break;

            default:
                Console.WriteLine("Unknown goal type. Goal was not created.");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals to record. Create a goal first.");
            return;
        }

        ListGoalNames();
        int index = ReadInt("Which goal did you accomplish? ") - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[index];
        int previousLevel = Math.Max(1, (_score / 500) + 1);
        int delta = selectedGoal.RecordEvent();

        _score += delta;
        if (delta > 0)
        {
            _streak++;
        }
        else if (delta < 0)
        {
            _streak = 0;
        }

        int newLevel = Math.Max(1, (_score / 500) + 1);
        if (newLevel > previousLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}: {GetTitleForLevel(newLevel)}! ***");
        }

        Console.WriteLine($"Current Score: {_score}");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file (e.g., goals.txt)? ");
        string filename = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Invalid filename. Save cancelled.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine($"{_score}|{_streak}");
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine($"Saved {_goals.Count} goal(s) to '{filename}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving file: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file (e.g., goals.txt)? ");
        string filename = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0)
            {
                Console.WriteLine("File is empty.");
                return;
            }

            string[] headerParts = lines[0].Split('|');
            _score = int.Parse(headerParts[0]);
            _streak = headerParts.Length > 1 ? int.Parse(headerParts[1]) : 0;

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] typeAndData = lines[i].Split(':', 2);
                if (typeAndData.Length < 2) continue;

                string goalType = typeAndData[0];
                string[] parts = typeAndData[1].Split('|');

                switch (goalType)
                {
                    case "SimpleGoal":
                        loadedGoals.Add(new SimpleGoal(
                            parts[0],
                            parts[1],
                            int.Parse(parts[2]),
                            bool.Parse(parts[3])
                        ));
                        break;

                    case "EternalGoal":
                        loadedGoals.Add(new EternalGoal(
                            parts[0],
                            parts[1],
                            int.Parse(parts[2])
                        ));
                        break;

                    case "ChecklistGoal":
                        loadedGoals.Add(new ChecklistGoal(
                            parts[0],
                            parts[1],
                            int.Parse(parts[2]),
                            int.Parse(parts[3]),
                            int.Parse(parts[4]),
                            int.Parse(parts[5])
                        ));
                        break;

                    case "NegativeGoal":
                        loadedGoals.Add(new NegativeGoal(
                            parts[0],
                            parts[1],
                            int.Parse(parts[2]),
                            int.Parse(parts[3])
                        ));
                        break;
                }
            }

            _goals = loadedGoals;
            Console.WriteLine($"Loaded {_goals.Count} goal(s) from '{filename}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading file: {ex.Message}");
        }
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}

