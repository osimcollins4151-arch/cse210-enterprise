using System.Diagnostics;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            switch (Console.ReadLine())
            {
                case "1":
                    new BreathingActivity().Run();
                    break;
                case "2":
                    new ReflectionActivity().Run();
                    break;
                case "3":
                    new ListingActivity().Run();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 4.");
                    break;
            }
        }
    }
}

abstract class Activity
{
    private readonly string _activityName;
    private readonly string _description;
    private int _durationSeconds;

    protected int DurationSeconds => _durationSeconds;

    protected Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
    }

    public void Run()
    {
        DisplayStartingMessage();
        PerformActivity();
        DisplayEndingMessage();
    }

    protected abstract void PerformActivity();

    protected void PauseWithSpinner(int seconds)
    {
        char[] spinner = { '|', '/', '-', '\\' };
        int frames = seconds * 4;

        for (int i = 0; i < frames; i++)
        {
            Console.Write($"\r{spinner[i % spinner.Length]}");
            Thread.Sleep(250);
        }

        Console.Write("\r \r");
    }

    protected void ShowCountdown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write($"{remaining} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    private void DisplayStartingMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"Welcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int duration) && duration > 0)
            {
                _durationSeconds = duration;
                break;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        PauseWithSpinner(3);
        Console.WriteLine();
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good job!");
        Console.WriteLine("You have completed the activity.");
        PauseWithSpinner(2);
        Console.WriteLine();
        Console.WriteLine($"You completed the {_activityName} for {DurationSeconds} seconds.");
        PauseWithSpinner(3);
        Console.WriteLine();
    }
}

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    protected override void PerformActivity()
    {
        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed.TotalSeconds < DurationSeconds)
        {
            int remaining = (int)Math.Ceiling(DurationSeconds - timer.Elapsed.TotalSeconds);
            int breathDuration = Math.Min(4, remaining);

            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");
            ShowCountdown(breathDuration);
            breatheIn = !breatheIn;
        }
    }
}

class ReflectionActivity : Activity
{
    private readonly RandomCycle _prompts = new RandomCycle(new[]
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    });

    private readonly RandomCycle _questions = new RandomCycle(new[]
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    });

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {_prompts.Next()} ---");
        Console.WriteLine();
        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < DurationSeconds)
        {
            Console.WriteLine();
            Console.Write($"> {_questions.Next()} ");

            int remaining = (int)Math.Ceiling(DurationSeconds - timer.Elapsed.TotalSeconds);
            PauseWithSpinner(Math.Min(5, remaining));
        }
    }
}

class ListingActivity : Activity
{
    private readonly RandomCycle _prompts = new RandomCycle(new[]
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    });

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {_prompts.Next()} ---");
        Console.WriteLine();
        Console.WriteLine("You may begin in:");
        ShowCountdown(5);

        Stopwatch timer = Stopwatch.StartNew();
        int itemCount = 0;

        while (timer.Elapsed.TotalSeconds < DurationSeconds)
        {
            Console.Write("> ");
            StringBuilder item = new StringBuilder();
            bool submitted = false;

            while (!submitted && timer.Elapsed.TotalSeconds < DurationSeconds)
            {
                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(50);
                    continue;
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    submitted = true;
                }
                else if (key.Key == ConsoleKey.Backspace && item.Length > 0)
                {
                    item.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    item.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }

            if (submitted && item.Length > 0)
            {
                itemCount++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} items.");
    }
}

class RandomCycle
{
    private readonly string[] _items;
    private int _nextIndex;

    // Creativity: prompts and questions are shuffled so each is used before any repeats.
    public RandomCycle(string[] items)
    {
        _items = items;
        Shuffle();
    }

    public string Next()
    {
        if (_nextIndex == _items.Length)
        {
            Shuffle();
        }

        return _items[_nextIndex++];
    }

    private void Shuffle()
    {
        for (int i = _items.Length - 1; i > 0; i--)
        {
            int swapIndex = Random.Shared.Next(i + 1);
            (_items[i], _items[swapIndex]) = (_items[swapIndex], _items[i]);
        }

        _nextIndex = 0;
    }
}
