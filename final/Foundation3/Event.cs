abstract class Event
{
    private readonly string _title;
    private readonly string _description;
    private readonly DateTime _dateTime;
    private readonly Address _address;

    protected Event(string title, string description, DateTime dateTime, Address address)
    {
        _title = title;
        _description = description;
        _dateTime = dateTime;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return $"Title: {_title}\nDescription: {_description}\n" +
               $"Date and time: {_dateTime:yyyy-MM-dd h:mm tt}\n" +
               $"Address:\n{_address.GetFormattedAddress()}";
    }

    public abstract string GetFullDetails();

    public string GetShortDescription()
    {
        return $"{GetEventType()} - {_title} - {_dateTime:yyyy-MM-dd}";
    }

    protected abstract string GetEventType();
}
