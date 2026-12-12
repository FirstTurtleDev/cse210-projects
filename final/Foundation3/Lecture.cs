class Lecture : Event
{
    private readonly string _speaker;
    private readonly int _capacity;

    public Lecture(string title, string description, DateTime dateTime, Address address, string speaker, int capacity)
        : base(title, description, dateTime, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    public override string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nEvent type: {GetEventType()}\n" +
               $"Speaker: {_speaker}\nCapacity: {_capacity}";
    }

    protected override string GetEventType()
    {
        return "Lecture";
    }
}
