
public class EternalGoal : Goal
{
    private int _timesRecorded;

    public EternalGoal(string shortName, string description, int points, int timesRecorded = 0)
        : base(shortName, description, points)
    {
        _timesRecorded = timesRecorded;
    }

    public override void RecordEvent()
    {
        _timesRecorded++;
    }

    // Eternal goals never become complete.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[∞] {GetShortName()} ({GetDescription()}) - Recorded {_timesRecorded} time(s)";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Encode(GetShortName())}|{Encode(GetDescription())}|{GetPoints()}|{_timesRecorded}";
    }

    private static string Encode(string value)
    {
        return System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value));
    }

    public static EternalGoal FromString(string[] parts)
    {
        return new EternalGoal(
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[1])),
            System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[2])),
            int.Parse(parts[3]),
            int.Parse(parts[4]));
    }
}
