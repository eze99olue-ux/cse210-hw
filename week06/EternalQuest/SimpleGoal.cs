
public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortName, string description, int points, bool isComplete = false)
        : base(shortName, description, points)
    {
        _isComplete = isComplete;
    }

    public override void RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
        }
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";

        return $"{status} {GetShortName()} ({GetDescription()})";
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{Encode(GetShortName())}|{Encode(GetDescription())}|{GetPoints()}|{_isComplete}";
    }

    private static string Encode(string value)
    {
        return System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value));
    }

    public static SimpleGoal FromString(string[] parts)
    {
        return new SimpleGoal(
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[1])),
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[2])),
            int.Parse(parts[3]),
            bool.Parse(parts[4]));
    }
}
