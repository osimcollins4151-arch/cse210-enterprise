using System;

class Program
{
    static void Main(string[] args)
    {
       List<Activity> activities = new List<Activity>();

       activities.Add(new Running(new DateTime(2026, 6, 1), 30, 5.0));
       activities.Add(new Running(new DateTime(2026, 6, 2), 45, 7.5));
       activities.Add(new Running(new DateTime(2026, 6, 3), 60, 10.0));

       activities.Add(new Cycling(new DateTime(2026, 6, 2), 45, 20));
       activities.Add(new Cycling(new DateTime(2026, 6, 3), 60, 25));
       activities.Add(new Cycling(new DateTime(2026, 6, 4), 75, 30));

       activities.Add(new Swimming(new DateTime(2026, 6, 3), 60, 30));
       activities.Add(new Swimming(new DateTime(2026, 6, 4), 75, 40));
       activities.Add(new Swimming(new DateTime(2026, 6, 5), 90, 50));

       for (int i = 0; i < activities.Count; i++)
       {
              Console.WriteLine(activities[i].GetSummary());
              if (i < activities.Count - 1
                  && activities[i].GetType() != activities[i + 1].GetType())
              {
                     Console.WriteLine();
              }
       }
    }
}