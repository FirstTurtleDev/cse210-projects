class Running : Activity
{
    private readonly double _distanceKm;

    public Running(DateTime date, int durationMinutes, double distanceKm)
        : base(date, durationMinutes)
    {
        _distanceKm = distanceKm;
    }

    public override double GetDistance()
    {
        return _distanceKm;
    }

    public override double GetSpeed()
    {
        return GetDistance() / (DurationMinutes / 60.0);
    }

    public override double GetPace()
    {
        return DurationMinutes / GetDistance();
    }
}
