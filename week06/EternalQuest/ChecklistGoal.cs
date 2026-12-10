using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = Math.Max(1, target);
        _bonus = bonus;
        _amountCompleted = Math.Max(0, amountCompleted);
    }

    public override int RecordEvent()
    {
        if (_amountCompleted >= _target)
        {
            Console.WriteLine($"You have already reached the target ({_target}/{_target}) for '{ShortName}'.");
            return 0;
        }

        _amountCompleted++;
        int totalEarned = Points;

        if (_amountCompleted == _target)
        {
            totalEarned += _bonus;
            Console.WriteLine($"Milestone achieved! You completed '{ShortName}' ({_amountCompleted}/{_target}) and earned {Points} points + a {_bonus}-point bonus!");
        }
        else
        {
            Console.WriteLine($"Nice progress! You recorded '{ShortName}' ({_amountCompleted}/{_target}) and earned {Points} points.");
        }

        return totalEarned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {ShortName} ({Description}) -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{ShortName}|{Description}|{Points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}

