public abstract class Goal
{
    private readonly string _shortName;
    private readonly string _description;
    private readonly int _points;

    protected Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public abstract int RecordEvent();

    public virtual int GetEventPoints()
    {
        return IsComplete() ? 0 : GetPoints();
    }
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    protected string GetSharedSaveFields()
    {
        return $"{_shortName}\t{_description}\t{_points}";
    }
}
