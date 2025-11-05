public abstract class Activity
{
    private string _date;
    private int _duration;
    private string _activity;


    public Activity(string date, int duration, string activity)
    {
        _date = date;
        _duration = duration;
        _activity = activity;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public abstract double GetDistance();
    

    public double GetSpeed()
    {
        return GetDistance() / _duration * 60;
    }

    public double GetPace()
    {
        return _duration / GetDistance();
    }
    
    public void Summary()
    {
        Console.WriteLine($"{_date} {_activity} ({_duration} min)-Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace {GetPace()} min per mile");
    }
}