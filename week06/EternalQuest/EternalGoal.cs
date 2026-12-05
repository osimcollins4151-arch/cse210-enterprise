class EternalGoal : Goal
{
    public override bool IsComplete => false;

    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return Points;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {Name} ({Description}) - Ongoing, {Points} points each time";
    }

    public override GoalSaveData ToSaveData()
    {
        return new GoalSaveData
        {
            Type = "Eternal",
            Name = Name,
            Description = Description,
            Points = Points
        };
    }
}