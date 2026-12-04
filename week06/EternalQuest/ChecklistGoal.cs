public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private readonly int _target;
    private readonly int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus) : this(name, description, points, target, bonus, 0)
    {
    }

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted) : base(name, description, points)
    {
        _amountCompleted = amountCompleted;
        _target = target;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        int points = GetEventPoints();
        if (!IsComplete())
        {
            _amountCompleted++;
        }

        return points;
    }

    public override int GetEventPoints()
    {
        if (IsComplete())
        {
            return 0;
        }

        if (_amountCompleted == _target - 1)
        {
            return checked(GetPoints() + _bonus);
        }

        return GetPoints();
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed: {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetSharedSaveFields()}\t{_bonus}\t{_target}\t{_amountCompleted}";
    }
}
