
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(
        string shortName,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted = 0)
        : base(shortName, description, points)
    {
        _target = target < 1 ? 1 : target;
        _bonus = bonus < 0 ? 0 : bonus;
        _amountCompleted = System.Math.Clamp(amountCompleted, 0, _target);
    }

    public override void RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted++;
        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public int GetAmountCompleted()
    {
        return _amountCompleted;
    }

    public int GetTarget()
    {
        return _target;
    }

    public int GetBonus()
    {
        return _bonus;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {GetShortName()} ({GetDescription()}) - Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{Encode(GetShortName())}|{Encode(GetDescription())}|{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }

    private static string Encode(string value)
    {
        return System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value));
    }

    public static ChecklistGoal FromString(string[] parts)
    {
        return new ChecklistGoal(
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[1])),
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[2])),
            int.Parse(parts[3]),
            int.Parse(parts[4]),
            int.Parse(parts[5]),
            int.Parse(parts[6]));
    }
}
