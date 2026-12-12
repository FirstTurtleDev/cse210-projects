class Program
{
    static void Main()
    {
        Lecture lecture = new Lecture(
            "Backyard Astronomy",
            "Learn how to find planets and constellations in the night sky.",
            new DateTime(2027, 1, 14, 19, 0, 0),
            new Address("120 Library Lane", "Boise", "ID", "USA"),
            "Jamie Rivera",
            75);

        Reception reception = new Reception(
            "Student Art Reception",
            "Meet the artists and see their work.",
            new DateTime(2027, 1, 22, 18, 30, 0),
            new Address("45 Gallery Street", "Boise", "ID", "USA"),
            "rsvp@example.com");

        OutdoorGathering gathering = new OutdoorGathering(
            "Saturday Park Cleanup",
            "Help pick up litter along the walking paths.",
            new DateTime(2027, 2, 6, 10, 0, 0),
            new Address("300 River Trail Road", "Boise", "ID", "USA"),
            "Partly cloudy, 45 F");

        List<Event> events = new() { lecture, reception, gathering };

        foreach (Event plannedEvent in events)
        {
            Console.WriteLine("Standard details");
            Console.WriteLine(plannedEvent.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("Full details");
            Console.WriteLine(plannedEvent.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("Short description");
            Console.WriteLine(plannedEvent.GetShortDescription());
            Console.WriteLine();
        }
    }
}
