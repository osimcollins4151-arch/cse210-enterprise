class ChecklistGoal : Goal
{
    private readonly int _target;
    private readonly int _bonus;
    private int _amountCompleted;

    public override bool IsComplete => _amountCompleted >= _target;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int target,
        int bonusPoints,
        int amountCompleted = 0)
        : base(name, description, points)
    {
        if (target <= 0 || bonusPoints < 0 || amountCompleted < 0 || amountCompleted > target)
        {
            throw new ArgumentException("Checklist target must be positive and progress must be within its target.");
        }

        _target = target;
        _bonus = bonusPoints;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        _amountCompleted++;
        return checked(Points + (_amountCompleted == _target ? _bonus : 0));
    }

    public override string GetDetailsString()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) - Completed {_amountCompleted}/{_target} times, {Points} points each, {_bonus} point bonus";
    }

    public override GoalSaveData ToSaveData()
    {
        return new GoalSaveData
        {
            Type = "Checklist",
            Name = Name,
            Description = Description,
            Points = Points,
            Target = _target,
            CompletionCount = _amountCompleted,
            BonusPoints = _bonus
        };
    }
}