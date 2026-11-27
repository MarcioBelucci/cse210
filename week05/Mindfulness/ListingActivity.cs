using System.Diagnostics;

public class ListingActivity : Activity
{
    private readonly string[] _prompts;

    public ListingActivity() : base("Listing", "Make a list of the good things that come to mind in response to a prompt.")
    {
        _prompts = ["Who are you grateful to have in your life?",
        "What personal strengths do you value?",
        "Who have you been able to help this week?",
        "What small moments brought you joy recently?",
        "Who inspires you?"];
    }

    public void Run()
    {
        DisplayStartingMessage();
        if (GetDuration() == 0)
        {
            return;
        }

        if (Console.IsInputRedirected)
        {
            Console.WriteLine("The timed listing activity requires an interactive terminal.\n");
            return;
        }

        Console.WriteLine(GetRandomPrompt());
        Console.Write("Start listing in: ");
        ShowCountDown(5);
        Console.WriteLine("\nEnter one item per line. Only submitted items count.");

        List<string> items = GetListFromUser();
        Console.WriteLine($"\nTime is up! You listed {items.Count} item(s).");
        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return _prompts[Random.Shared.Next(_prompts.Length)];
    }

    private List<string> GetListFromUser()
    {
        Console.Write("> ");
        string item = "";
        List<string> items = new List<string>();
        TimeSpan duration = TimeSpan.FromSeconds(GetDuration());
        Stopwatch timer = Stopwatch.StartNew();
        while (timer.Elapsed < duration)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(20);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(item))
                {
                    items.Add(item);
                }

                item = "";
                Console.Write("\n> ");
            }
            else if (key.Key == ConsoleKey.Backspace && item.Length > 0)
            {
                item = item.Substring(0, item.Length - 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                item += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }

        return items;
    }
}
