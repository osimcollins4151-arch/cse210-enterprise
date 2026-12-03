using System.Text.Json;

class Program
{
    private const string DefaultSaveFile = "eternalquest.json";
    private readonly List<Goal> _goals = new();
    private long _score;

    static void Main(string[] args)
    {
        new Program().Run();
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    private void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points. Level {GetLevel()} - {GetLevelTitle()}");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create a new goal");
            Console.WriteLine("  2. List goals");
            Console.WriteLine("  3. Record an event");
            Console.WriteLine("  4. Show score and level");
            Console.WriteLine("  5. Save goals and score");
            Console.WriteLine("  6. Load goals and score");
            Console.WriteLine("  7. Quit");
            Console.Write("Select an option: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        CreateGoal();
                        break;
                    case "2":
                        ListGoals();
                        break;
                    case "3":
                        RecordEvent();
                        break;
                    case "4":
                        DisplayScore();
                        break;
                    case "5":
                        Save();
                        break;
                    case "6":
                        Load();
                        break;
                    case "7":
                    case null:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Please select a number from 1 to 7.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                running = false;
            }
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("Goal types:");
        Console.WriteLine("  1. Simple goal (complete once)");
        Console.WriteLine("  2. Eternal goal (repeatable)");
        Console.WriteLine("  3. Checklist goal (complete a number of times)");
        string goalType = ReadInput("Choose a goal type: ");

        if (goalType != "1" && goalType != "2" && goalType != "3")
        {
            Console.WriteLine("That is not a valid goal type.");
            return;
        }

        string name = ReadRequiredText("What is the goal name? ");
        string description = ReadRequiredText("What is the goal description? ");
        long points = ReadPositiveLong("How many points is this goal worth? ");

        switch (goalType)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times must it be completed? ");
                long bonus = ReadNonNegativeLong("How many bonus points are awarded on completion? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
        }

        Console.WriteLine("Goal created.");
    }

    private void ListGoals()
    {
        Console.WriteLine();
        Console.WriteLine("Your goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        ListGoals();
        int selection = ReadIntInRange("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[selection - 1];

        if (goal.IsComplete)
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        long oldLevel = GetLevel();
        long earned = goal.RecordEvent();
        _score = checked(_score + earned);
        Console.WriteLine($"Great work! You earned {earned} points.");

        long newLevel = GetLevel();
        if (newLevel > oldLevel)
        {
            Console.WriteLine($"Level up! You reached level {newLevel}: {GetLevelTitle()}.");
        }

        Console.WriteLine($"Your score is now {_score} points.");
    }

    private void DisplayScore()
    {
        Console.WriteLine($"Score: {_score} points");
        Console.WriteLine($"Level: {GetLevel()} - {GetLevelTitle()}");
        Console.WriteLine($"Points until next level: {1000 - (_score % 1000)}");
    }

    private void Save()
    {
        string path = ReadSavePath();
        SaveData data = new()
        {
            Version = 1,
            Score = _score,
            Goals = _goals.Select(goal => goal.ToSaveData()).ToList()
        };

        try
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
            Console.WriteLine($"Progress saved to {path}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not save progress: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not save progress: {exception.Message}");
        }
    }

    private void Load()
    {
        string path = ReadSavePath();

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonSerializer.Deserialize<SaveData>(json)
                ?? throw new InvalidDataException("The save file is empty or invalid.");

            if (data.Version != 1)
            {
                throw new InvalidDataException($"Unsupported save file version: {data.Version}.");
            }

            if (data.Score < 0 || data.Goals == null)
            {
                throw new InvalidDataException("The save file contains invalid progress.");
            }

            List<Goal> loadedGoals = data.Goals.Select(Goal.FromSaveData).ToList();
            _goals.Clear();
            _goals.AddRange(loadedGoals);
            _score = data.Score;
            Console.WriteLine($"Progress loaded from {path}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
        catch (JsonException exception)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Could not load progress: {exception.Message}");
        }
    }

    private string ReadSavePath()
    {
        string path = ReadInput($"File path (blank for {DefaultSaveFile}): ");
        return string.IsNullOrWhiteSpace(path) ? DefaultSaveFile : path.Trim();
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            string value = ReadInput(prompt).Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Please enter some text.");
        }
    }

    private static long ReadPositiveLong(string prompt)
    {
        while (true)
        {
            if (long.TryParse(ReadInput(prompt), out long value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }

    private static long ReadNonNegativeLong(string prompt)
    {
        while (true)
        {
            if (long.TryParse(ReadInput(prompt), out long value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number that is zero or greater.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadInput(prompt), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }

    private static int ReadIntInRange(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            if (int.TryParse(ReadInput(prompt), out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Please enter a number from {minimum} to {maximum}.");
        }
    }

    // Creativity: every 1,000 points unlocks a new level title and a celebratory level-up message.
    private long GetLevel()
    {
        return (_score / 1000) + 1;
    }

    private string GetLevelTitle()
    {
        return GetLevel() switch
        {
            1 => "Novice Seeker",
            2 => "Steadfast Disciple",
            3 => "Quest Champion",
            _ => "Eternal Hero"
        };
    }
}

abstract class Goal
{
    private readonly string _name;
    private readonly string _description;
    private readonly long _points;

    protected string Name => _name;
    protected string Description => _description;
    protected long Points => _points;

    public abstract bool IsComplete { get; }

    protected Goal(string name, string description, long points)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description) || points <= 0)
        {
            throw new ArgumentException("Goals need a name, description, and positive point value.");
        }

        _name = name;
        _description = description;
        _points = points;
    }

    public abstract long RecordEvent();
    public abstract string GetDetailsString();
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

class SimpleGoal : Goal
{
    private bool _isComplete;

    public override bool IsComplete => _isComplete;

    public SimpleGoal(string name, string description, long points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override long RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return Points;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) - {Points} points";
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

class EternalGoal : Goal
{
    public override bool IsComplete => false;

    public EternalGoal(string name, string description, long points)
        : base(name, description, points)
    {
    }

    public override long RecordEvent()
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

class ChecklistGoal : Goal
{
    private readonly int _target;
    private readonly long _bonusPoints;
    private int _completionCount;

    public override bool IsComplete => _completionCount >= _target;

    public ChecklistGoal(
        string name,
        string description,
        long points,
        int target,
        long bonusPoints,
        int completionCount = 0)
        : base(name, description, points)
    {
        if (target <= 0 || bonusPoints < 0 || completionCount < 0 || completionCount > target)
        {
            throw new ArgumentException("Checklist target must be positive and progress must be within its target.");
        }

        _target = target;
        _bonusPoints = bonusPoints;
        _completionCount = completionCount;
    }

    public override long RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        _completionCount++;
        return Points + (_completionCount == _target ? _bonusPoints : 0);
    }

    public override string GetDetailsString()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) - Completed {_completionCount}/{_target} times, {Points} points each, {_bonusPoints} point bonus";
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
            CompletionCount = _completionCount,
            BonusPoints = _bonusPoints
        };
    }
}

class SaveData
{
    public int Version { get; set; }
    public long Score { get; set; }
    public List<GoalSaveData> Goals { get; set; }
}

class GoalSaveData
{
    public string Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public long Points { get; set; }
    public bool? IsComplete { get; set; }
    public int? Target { get; set; }
    public int? CompletionCount { get; set; }
    public long? BonusPoints { get; set; }
}
