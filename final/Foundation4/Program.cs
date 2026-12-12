class Program
{
    static void Main()
    {
        List<Activity> activities = new()
        {
            new Running(new DateTime(2026, 12, 7), 30, 5.0),
            new Cycling(new DateTime(2026, 12, 8), 45, 24.0),
            new Swimming(new DateTime(2026, 12, 9), 40, 32)
        };

        // Extra feature: total the distance and exercise time for all workouts.
        double totalDistance = 0;
        int totalMinutes = 0;

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
            totalDistance += activity.GetDistance();
            totalMinutes += activity.DurationMinutes;
        }

        Console.WriteLine();
        Console.WriteLine($"Workout totals: {activities.Count} workouts, {totalDistance:F2} km, {totalMinutes} min");
    }
}

/***
        double quantity = 15;
        if(quantity <= 12)
        {
            Console.Write("More than a dozen");
            Console.WriteLine("Needs multiple shipments");
        }
        ***/

        //Write a C# do ... while loop that asks the user to enter Y or N, gets the user's input,
        //and keeps repeating as long as the user does not input "N"

        /***
        bool tocontinue = false;
        do
        {

            Console.Write("Type 'Y' or 'N' ");
            string userinput = Console.ReadLine();
            if(userinput == "Y")
            {
                tocontinue = true;
            }
            else if(userinput == "N")
            {
                tocontinue = false;
            }
        }
        while(tocontinue == true);
        ***/
