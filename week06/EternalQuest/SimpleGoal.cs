class SimpleGoal : Goal
{
    private bool _isComplete;

    public override bool IsComplete => _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return Points;
    }

    public override GoalSaveData ToSaveData()
    {
        return new GoalSaveData
        {
            Type = "Simple",
            Name = Name,
            Description = Description,
            Points = Points,
            IsComplete = _isComplete
        };
    }
}