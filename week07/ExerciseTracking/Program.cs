using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running(new DateTime(2022, 11, 3), 30, 4.8);
        Cycling cycling = new Cycling(new DateTime(2022, 11, 4), 45, 24.0);
        Swimming swimming = new Swimming(new DateTime(2022, 11, 5), 25, 20);

        List<Activity> activities = new List<Activity>();
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
