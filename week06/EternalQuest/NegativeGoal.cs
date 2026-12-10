using System;

public class NegativeGoal : Goal
{
    private int _timesTriggered;

    public NegativeGoal(string name, string description, int points, int timesTriggered = 0)
        : base(name, description, points)
    {
        _timesTriggered = Math.Max(0, timesTriggered);
    }

    public override int RecordEvent()
    {
        _timesTriggered++;
        int penalty = -Math.Abs(Points);
        Console.WriteLine($"Setback recorded for '{ShortName}' (triggered {_timesTriggered} time(s)): {penalty} points. Reset and keep moving forward!");
        return penalty;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {ShortName} ({Description}) -- Setbacks logged: {_timesTriggered} (-{Math.Abs(Points)} pts each)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{ShortName}|{Description}|{Math.Abs(Points)}|{_timesTriggered}";
    }
}

