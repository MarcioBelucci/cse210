using System.Diagnostics;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected int GetDuration()
    {
        return _duration;
    }
    
    protected void DisplayStartingMessage()
    {
        _duration = 0;
        Console.WriteLine($"\nWelcome to the {_name} Activity.\n");
        Console.WriteLine(_description);

        while (true)
        {
            Console.Write("\nHow long, in seconds, would you like for your session? ");
            string input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            try
            {
                int seconds = int.Parse(input);

                if (seconds > 0)
                {
                    _duration = seconds;
                    break;
                }

                Console.WriteLine("Please enter a positive whole number.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number is too large or too small.");
            }
        }

        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!");
        ShowSpinner(2);
        string unit = _duration == 1 ? "second" : "seconds";
        Console.WriteLine($"\nYou have completed {_duration} {unit} of the {_name} Activity.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected static void ShowSpinner(int seconds)
    {
        TimeSpan duration = TimeSpan.FromSeconds(seconds);
        const string frames = "|/-\\";
        Stopwatch timer = Stopwatch.StartNew();
        int index = 0;
        while (timer.Elapsed < duration)
        {
            Console.Write(frames[index % frames.Length]);
            SleepUntilNextFrame(duration - timer.Elapsed, 125);
            Console.Write("\b \b");
            index++;
        }
    }

    protected static void ShowCountDown(int second)
    {
        TimeSpan duration = TimeSpan.FromSeconds(second);
        Stopwatch timer = Stopwatch.StartNew();
        TimeSpan remaining = duration - timer.Elapsed;
        while (remaining > TimeSpan.Zero)
        {
            string number = Math.Ceiling(remaining.TotalSeconds).ToString();
            Console.Write(number);
            SleepUntilNextFrame(duration - timer.Elapsed, 1000);
            Console.Write(new string('\b', number.Length));
            Console.Write(new string(' ', number.Length));
            Console.Write(new string('\b', number.Length));
            remaining = duration - timer.Elapsed;
        }
    }

    private static void SleepUntilNextFrame(TimeSpan remaining, int frameMilliseconds)
    {
        int milliseconds = (int)Math.Ceiling(Math.Clamp(remaining.TotalMilliseconds, 0, frameMilliseconds));
        Thread.Sleep(milliseconds);
    }
}
