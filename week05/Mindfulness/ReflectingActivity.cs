using System.Diagnostics;

class ReflectingActivity : Activity
{
    private readonly string[] _prompts =
    {
        "Recall a time you spoke up for someone.",
        "Recall a challenge you worked hard to overcome.",
        "Recall a time you helped someone through a difficult day.",
        "Recall a time you gave up something to help another person."
    };

    private readonly string[] _questions;
    private int _questionIndex;

    public ReflectingActivity() : base("Reflecting", "Think back to a moment when you showed strength and consider how you can draw on it again.")
    {
        _questions = ["What made the experience meaningful?",
        "What helped you take the first step?",
        "How did you feel when it was over?",
        "What would you do the same way again?",
        "What did the experience teach you about yourself?",
        "Where else could you apply what you learned?",
        "How could you remind yourself of this experience?"];
    }

    public void Run()
    {
        DisplayStartingMessage();
        if (GetDuration() == 0)
        {
            return;
        }

        DisplayPrompt();
        Console.Write("Press Enter when you have an experience in mind. ");
        if (Console.ReadLine() == null)
        {
            return;
        }

        Console.Write("Questions will begin in: ");
        ShowCountDown(3);
        Console.WriteLine();

        _questionIndex = _questions.Length;
        DisplayQuestions();
        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return _prompts[Random.Shared.Next(_prompts.Length)];
    }

    private string GetRandomQuestion()
    {
        if (_questionIndex == _questions.Length)
        {
            Random.Shared.Shuffle(_questions);
            _questionIndex = 0;
        }

        return _questions[_questionIndex++];
    }

    private void DisplayPrompt()
    {
        Console.WriteLine(GetRandomPrompt());
    }

    private void DisplayQuestions()
    {
        Stopwatch timer = Stopwatch.StartNew();
        int duration = GetDuration();
        int remainingSeconds = duration;
        while (remainingSeconds > 0)
        {
            Console.Write($"> {GetRandomQuestion()} ");
            ShowSpinner(Math.Min(remainingSeconds, 8));
            Console.WriteLine();
            remainingSeconds = duration - (int)timer.Elapsed.TotalSeconds;
        }
    }
}
