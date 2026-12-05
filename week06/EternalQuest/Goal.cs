abstract class Goal
{
    private readonly string _shortName;
    private readonly string _description;
    private readonly int _points;

    protected string Name => _shortName;
    protected string Description => _description;
    protected int Points => _points;

    public abstract bool IsComplete { get; }

    protected Goal(string name, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description) || points <= 0)
        {
            throw new ArgumentException("Goals need a name, description, and positive point value.");
        }

        _shortName = name;
        _description = description;
        _points = points;
    }

    public abstract int RecordEvent();

    public virtual string GetDetailsString()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) - {Points} points";
    }

    public abstract GoalSaveData ToSaveData();

    public static Goal FromSaveData(GoalSaveData data)
    {
        if (data == null)
        {
            throw new InvalidDataException("The save file contains an empty goal.");
        }

        return data.Type switch
        {
            "Simple" when !data.IsComplete.HasValue || data.Target.HasValue || data.CompletionCount.HasValue || data.BonusPoints.HasValue
                => throw new InvalidDataException("The simple goal data is invalid."),
            "Simple" => new SimpleGoal(data.Name, data.Description, data.Points, data.IsComplete.Value),
            "Eternal" when data.IsComplete.HasValue || data.Target.HasValue || data.CompletionCount.HasValue || data.BonusPoints.HasValue
                => throw new InvalidDataException("The eternal goal data is invalid."),
            "Eternal" => new EternalGoal(data.Name, data.Description, data.Points),
            "Checklist" when data.IsComplete.HasValue || !data.Target.HasValue || !data.CompletionCount.HasValue || !data.BonusPoints.HasValue
                => throw new InvalidDataException("The checklist goal data is invalid."),
            "Checklist" => new ChecklistGoal(data.Name, data.Description, data.Points, data.Target.Value, data.BonusPoints.Value, data.CompletionCount.Value),
            _ => throw new InvalidDataException($"Unknown goal type: {data.Type}.")
        };
    }
}

class GoalSaveData
{
    public string Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Points { get; set; }
    public bool? IsComplete { get; set; }
    public int? Target { get; set; }
    public int? CompletionCount { get; set; }
    public int? BonusPoints { get; set; }
}