class Order
{
    private readonly Customer _customer;
    private readonly List<Product> _products = new();

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetTotalCost()
    {
        decimal total = 0m;
        foreach (Product product in _products)
        {
            total += product.GetTotalCost();
        }

        decimal shipping = _customer.IsInUSA() ? 5m : 35m;
        return total + shipping;
    }

    public string GetPackingLabel()
    {
        List<string> labelLines = new();
        foreach (Product product in _products)
        {
            labelLines.Add($"{product.Name} ({product.ProductId})");
        }

        return string.Join(Environment.NewLine, labelLines);
    }

    public string GetShippingLabel()
    {
        return string.Join(Environment.NewLine, _customer.Name, _customer.GetFormattedAddress());
    }
}
