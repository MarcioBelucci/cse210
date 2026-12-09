using System;

abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetType().Name} ({GetMinutes()} min): " +
               $"Distance {GetDistance():0.0#} km, Speed: {GetSpeed():0.0#} kph, " +
               $"Pace: {GetPace():0.0#} min per km";
    }
}
