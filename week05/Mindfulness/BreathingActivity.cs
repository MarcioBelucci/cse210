using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "Slow your breathing and focus on each inhale and exhale.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        int duration = GetDuration();
        if (duration == 0)
        {
            return;
        }

        Stopwatch timer = Stopwatch.StartNew();
        bool inhale = true;

        int remainingSeconds = duration;
        while (remainingSeconds > 0)
        {
            Console.Write(inhale ? "Breathe in... " : "Breathe out... ");
            ShowCountDown(Math.Min(remainingSeconds, inhale ? 4 : 6));
            Console.WriteLine();
            inhale = !inhale;
            remainingSeconds = duration - (int)timer.Elapsed.TotalSeconds;
        }

        DisplayEndingMessage();
    }
}
