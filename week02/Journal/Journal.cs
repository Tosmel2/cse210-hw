using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{
    private List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry newEntry)
    {
        _entries.Add(newEntry);
    }

    public void DisplayAll()
    {
        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void SaveToFile(string file)
    {
        using (StreamWriter outputFile = new StreamWriter(file))
        {
            // Write CSV header compatible with spreadsheet applications
            outputFile.WriteLine("Date,Prompt,Entry");

            foreach (Entry entry in _entries)
            {
                string date = EscapeCsvField(entry.GetDate());
                string prompt = EscapeCsvField(entry.GetPromptText());
                string text = EscapeCsvField(entry.GetEntryText());

                outputFile.WriteLine($"{date},{prompt},{text}");
            }
        }
        Console.WriteLine("Journal successfully saved to file.");
    }

    public void LoadFromFile(string file)
    {
        _entries.Clear();

        string[] lines = File.ReadAllLines(file);
        bool isFirstLine = true;

        foreach (string line in lines)
        {
            if (isFirstLine)
            {
                isFirstLine = false;
                // Skip header row if present
                if (line.StartsWith("Date,"))
                {
                    continue;
                }
            }

            List<string> parts = ParseCsvLine(line);
            if (parts.Count >= 3)
            {
                string date = parts[0];
                string prompt = parts[1];
                string text = parts[2];

                Entry entry = new Entry(date, prompt, text);
                _entries.Add(entry);
            }
        }
        Console.WriteLine("Journal successfully loaded from file.");
    }

    private string EscapeCsvField(string field)
    {
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }

    private List<string> ParseCsvLine(string line)
    {
        List<string> result = new List<string>();
        bool inQuotes = false;
        string currentField = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    currentField += '"';
                    i++; // Skip escaped quote
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentField);
                currentField = "";
            }
            else
            {
                currentField += c;
            }
        }
        result.Add(currentField);
        return result;
    }
}