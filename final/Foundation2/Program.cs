using System.Globalization;

class Program
{
    static void Main()
    {
        Address domesticAddress = new Address("100 Example Lane", "Boise", "ID", "USA");
        Order domesticOrder = new Order(new Customer("Taylor Morgan", domesticAddress));
        domesticOrder.AddProduct(new Product("Notebook", "NB-101", 12.50m, 2));
        domesticOrder.AddProduct(new Product("Pen Set", "PS-208", 4.75m, 3));
        domesticOrder.AddProduct(new Product("Index Cards", "IC-314", 4.25m, 1));

        Address internationalAddress = new Address("200 Sample Avenue", "Ottawa", "ON", "Canada");
        Order internationalOrder = new Order(new Customer("Cameron Lee", internationalAddress));
        internationalOrder.AddProduct(new Product("Sketchbook", "SK-421", 18.00m, 2));
        internationalOrder.AddProduct(new Product("Pencil Set", "PL-512", 7.20m, 1));

        List<Order> orders = new() { domesticOrder, internationalOrder };
        CultureInfo usd = CultureInfo.GetCultureInfo("en-US");

        for (int index = 0; index < orders.Count; index++)
        {
            Order order = orders[index];
            Console.WriteLine($"Order {index + 1}");
            Console.WriteLine("Packing label");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine("Shipping label");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total: {order.GetTotalCost().ToString("C", usd)}");
            Console.WriteLine();
        }
    }
}
