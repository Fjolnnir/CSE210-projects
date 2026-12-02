using System;

public class Swimming : Activity
{
    private int _laps;
    private const double LAP_LENGTH_METERS = 50.0;
    private const double METERS_PER_KM = 1000.0;
    private const double KM_TO_MILES = 0.62;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return (_laps * LAP_LENGTH_METERS / METERS_PER_KM) * KM_TO_MILES;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * MINUTES_PER_HOUR;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }
}