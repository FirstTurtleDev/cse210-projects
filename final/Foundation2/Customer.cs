class Customer
{
    private readonly string _name;
    private readonly Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public string Name => _name;

    public bool IsInUSA()
    {
        return _address.IsInUSA();
    }

    public string GetFormattedAddress()
    {
        return _address.GetFormattedAddress();
    }
}
