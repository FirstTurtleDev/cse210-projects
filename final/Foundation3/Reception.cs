class Reception : Event
{
    private readonly string _rsvpEmail;

    public Reception(string title, string description, DateTime dateTime, Address address, string rsvpEmail)
        : base(title, description, dateTime, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nEvent type: {GetEventType()}\nRSVP email: {_rsvpEmail}";
    }

    protected override string GetEventType()
    {
        return "Reception";
    }
}
