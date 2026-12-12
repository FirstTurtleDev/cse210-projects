class Swimming : Activity
{
    private readonly int _lapCount;

    public Swimming(DateTime date, int durationMinutes, int lapCount)
        : base(date, durationMinutes)
    {
        _lapCount = lapCount;
    }

    public override double GetDistance()
    {
        return _lapCount * 50.0 / 1000.0;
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
