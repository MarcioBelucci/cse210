public class GoalManager
{
    private const int _pointsPerLevel = 500;
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public void Start()
    {
        while (true)
        {
            DisplayPlayerInfo();
            Console.WriteLine("1. Create goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save goals");
            Console.WriteLine("4. Load goals");
            Console.WriteLine("5. Record event");
            Console.WriteLine("6. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            switch (choice?.Trim())
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                case null:
                    return;
                default:
                    Console.WriteLine("Select an option from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        int pointsToNextLevel = _pointsPerLevel - _score % _pointsPerLevel;
        Console.WriteLine($"\nYou have {_score} points. Level {level}.");
        Console.WriteLine($"Points to the next level: {pointsToNextLevel}.");
    }

    public void ListGoalNames()
    {
        for (int index = 0; index < _goals.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {_goals[index].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }

        for (int index = 0; index < _goals.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {_goals[index].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("1. Simple goal");
        Console.WriteLine("2. Eternal goal");
        Console.WriteLine("3. Checklist goal");

        int? type = ReadNumber("Goal type: ", 1, 3);
        if (type == null)
        {
            return;
        }

        string name = ReadGoalText("Goal name: ");
        string description = ReadGoalText("Description: ");
        int? points = ReadNumber("Points per event: ", 1, int.MaxValue);
        if (name == null || description == null || points == null)
        {
            return;
        }

        switch (type.Value)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, points.Value));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, description, points.Value));
                break;
            case 3:
                int? target = ReadNumber("Number of times required: ", 1, int.MaxValue);
                int? bonus = ReadNumber("Completion bonus: ", 0, int.MaxValue);
                if (target == null || bonus == null)
                {
                    return;
                }

                _goals.Add(new ChecklistGoal(name, description, points.Value, target.Value, bonus.Value));
                break;
        }

        Console.WriteLine("Goal created.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        ListGoalNames();
        int? selection = ReadNumber("Which goal did you complete? ", 1, _goals.Count);
        if (selection == null)
        {
            return;
        }

        Goal goal = _goals[selection.Value - 1];
        int previousLevel = GetLevel();
        int points;
        try
        {
            points = goal.GetEventPoints();
            if (points > int.MaxValue - _score)
            {
                throw new OverflowException();
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("This event would exceed the score limit.");
            return;
        }
        if (points == 0)
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        _score += goal.RecordEvent();
        Console.WriteLine($"You earned {points} points!");

        int level = GetLevel();
        if (level > previousLevel)
        {
            Console.WriteLine($"Congratulations! You reached level {level}.");
        }
    }

    public void SaveGoals()
    {
        string filename = ReadGoalText("Enter a filename to save to: ");
        if (filename == null)
        {
            return;
        }

        try
        {
            List<string> lines = new List<string>();
            lines.Add(_score.ToString());
            foreach (Goal goal in _goals)
            {
                lines.Add(goal.GetStringRepresentation());
            }

            string path = Path.GetFullPath(filename);
            string temporaryPath = Path.Combine(Path.GetDirectoryName(path), Path.GetRandomFileName());
            try
            {
                File.WriteAllLines(temporaryPath, lines);
                File.Move(temporaryPath, path, true);
            }
            finally
            {
                File.Delete(temporaryPath);
            }

            Console.WriteLine("Goals saved.");
        }
        catch (IOException error)
        {
            Console.WriteLine($"Could not save goals: {error.Message}");
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine($"Could not save goals: {error.Message}");
        }
        catch (ArgumentException error)
        {
            Console.WriteLine($"Could not save goals: {error.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadGoalText("Enter a filename to load from: ");
        if (filename == null)
        {
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0)
            {
                throw new FormatException("The file is empty.");
            }

            int score = int.Parse(lines[0]);
            if (score < 0)
            {
                throw new FormatException("The score must be zero or greater.");
            }

            List<Goal> goals = new List<Goal>();
            for (int index = 1; index < lines.Length; index++)
            {
                goals.Add(ReadSavedGoal(lines[index]));
            }

            _goals = goals;
            _score = score;
            Console.WriteLine("Goals loaded.");
        }
        catch (IOException error)
        {
            Console.WriteLine($"Could not load goals: {error.Message}");
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine($"Could not load goals: {error.Message}");
        }
        catch (ArgumentException error)
        {
            Console.WriteLine($"Could not load goals: {error.Message}");
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Could not load goals: {error.Message}");
        }
        catch (OverflowException error)
        {
            Console.WriteLine($"Could not load goals: {error.Message}");
        }
    }

    private static Goal ReadSavedGoal(string line)
    {
        string[] record = line.Split(':', 2);
        if (record.Length != 2)
        {
            throw new FormatException("The goal record is incomplete.");
        }

        char separator = record[1].Contains('\t') ? '\t' : ',';
        string[] fields = record[1].Split(separator);
        if (fields.Length < 3 || string.IsNullOrWhiteSpace(fields[0]) || string.IsNullOrWhiteSpace(fields[1]))
        {
            throw new FormatException("Name, description, or points are missing.");
        }

        string name = fields[0];
        string description = fields[1];
        int points = int.Parse(fields[2]);
        if (points <= 0)
        {
            throw new FormatException("Goal points must be positive.");
        }

        string goalType = record[0];
        if (goalType == "SimpleGoal" && fields.Length == 4)
        {
            return new SimpleGoal(name, description, points, bool.Parse(fields[3]));
        }
        else if (goalType == "EternalGoal" && fields.Length == 3)
        {
            return new EternalGoal(name, description, points);
        }
        else if (goalType == "ChecklistGoal" && fields.Length == 6)
        {
            int bonus = int.Parse(fields[3]);
            int target = int.Parse(fields[4]);
            int amountCompleted = int.Parse(fields[5]);
            if (bonus < 0 || target < 1 || amountCompleted < 0 || amountCompleted > target)
            {
                throw new FormatException("Invalid progress, bonus, or target.");
            }

            return new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
        }
        else
        {
            throw new FormatException("Invalid goal type or fields.");
        }
    }

    private static string ReadGoalText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(input) && !input.Contains('\t'))
            {
                return input.Trim();
            }

            Console.WriteLine("Enter non-empty text without tabs.");
        }
    }

    private static int? ReadNumber(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                return null;
            }

            try
            {
                int number = int.Parse(input);
                if (number >= minimum && number <= maximum)
                {
                    return number;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter a whole number.");
                continue;
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number is outside the allowed range.");
                continue;
            }

            Console.WriteLine($"Enter a number from {minimum} to {maximum}.");
        }
    }

    private int GetLevel()
    {
        return _score / _pointsPerLevel + 1;
    }
}
