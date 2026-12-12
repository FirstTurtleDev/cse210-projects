class OutdoorGathering : Event
{
    private readonly string _weatherForecast;

    public OutdoorGathering(string title, string description, DateTime dateTime, Address address, string weatherForecast)
        : base(title, description, dateTime, address)
    {
        _weatherForecast = weatherForecast;
    }

    public override string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nEvent type: {GetEventType()}\nWeather forecast: {_weatherForecast}";
    }

    protected override string GetEventType()
    {
        return "Outdoor Gathering";
    }
}
